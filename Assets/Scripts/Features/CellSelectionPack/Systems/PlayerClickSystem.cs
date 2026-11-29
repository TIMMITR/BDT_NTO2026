using System;
using System.Collections.Generic;
using Configs;
using Features.CellSelectionPack.Components;
using Features.CellSelectionPack.Requests;
using Features.CellSelectionPack.Tags;
using Features.FightPack.Components;
using Features.GridPack;
using Features.GridPack.Components;
using Features.GridPack.Data;
using Features.InputPack.Requests;
using Features.SpeedPack;
using Features.SpellPack.Components;
using Features.StatePack.Components;
using Features.TutorialPack.Components;
using Features.UnitPack.Components;
using Features.UnitPack.Requests;
using Global;
using Scellecs.Morpeh;

namespace Features.CellSelectionPack.Systems
{
    public class PlayerClickSystem : ISystem
    {
        public World World { get; set; }

        private Singletone<TurnPhaseComponent> _turnPhase; // todo возможно не стоит так выносить
        private Singletone<GridComponent> _grid;
        private Singletone<PlayerSelectionTag> _selection;
        private Singletone<UsedSpellsComponent> _usedSpells;
        private Singletone<TutorialComponent> _tutorial;

        private Stash<ChosenCellComponent> _chosenCellStash;
        private Stash<SelectedUnitComponent> _selectedUnitStash;
        private Stash<SpeedComponent> _speedStash;
        private Stash<UnitComponent> _unitStash;
        private Stash<PlannedPathComponent> _plannedPathStash;
        private Stash<PlannedAttackComponent> _plannedAttackStash;
        private Stash<AttackDesireComponent> _attackDesireStash;
        private Stash<SpellListComponent> _spellListStash;

        private Stash<BusyTag> _busyTag;
        private Stash<PlayerSelectionTag> _selectionTag;
        
        private Request<SelectUnitRequest> _selectRequest;
        private Request<DeselectUnitRequest> _deselectRequest;
        private Request<MoveUnitRequest> _moveUnitRequest;

        private Event<LmbStartEvent> _lmbEvent;
        
        public void OnAwake()
        {
            _grid = new Singletone<GridComponent>(World);
            _selection = new Singletone<PlayerSelectionTag>(World);
            _turnPhase = new Singletone<TurnPhaseComponent>(World);
            _usedSpells = new Singletone<UsedSpellsComponent>(World);
            _tutorial = new Singletone<TutorialComponent>(World);

            _chosenCellStash = World.GetStash<ChosenCellComponent>();
            _selectedUnitStash = World.GetStash<SelectedUnitComponent>();
            _speedStash = World.GetStash<SpeedComponent>();
            _unitStash = World.GetStash<UnitComponent>();
            _plannedPathStash = World.GetStash<PlannedPathComponent>();
            _plannedAttackStash = World.GetStash<PlannedAttackComponent>();
            _attackDesireStash = World.GetStash<AttackDesireComponent>();
            _spellListStash = World.GetStash<SpellListComponent>();
            
            _busyTag = World.GetStash<BusyTag>();
            _selectionTag = World.GetStash<PlayerSelectionTag>();

            _selectRequest = World.GetRequest<SelectUnitRequest>();
            _deselectRequest = World.GetRequest<DeselectUnitRequest>();
            _moveUnitRequest = World.GetRequest<MoveUnitRequest>();
            
            _lmbEvent = World.GetEvent<LmbStartEvent>();

            var ent = World.CreateEntity();
            _selectionTag.Add(ent);
            
            _selection = new Singletone<PlayerSelectionTag>(World);
        }

        public void OnUpdate(float deltaTime)
        {
            var clicked = false;
            
            foreach (var _ in _lmbEvent.publishedChanges)
                clicked = true;

            if (!clicked || _turnPhase.Comp.phase != TurnPhase.Player)
                return;

            var selection = _selection.Entity;

            if (!_chosenCellStash.Has(selection))
                return;

            var cell = _chosenCellStash.Get(selection).cellCoord;
            var isAvailable = IsAvailableUnit(cell, out var unit);

            if (!_selectedUnitStash.Has(selection))
            {
                if (isAvailable)
                    _selectRequest.Publish(new SelectUnitRequest(unit));
                return;
            }

            var selected = _selectedUnitStash.Get(selection).unit;

            if (isAvailable)
            {
                if (unit == selected)
                    _deselectRequest.Publish(new DeselectUnitRequest());
                else
                    _selectRequest.Publish(new SelectUnitRequest(unit));
                return;
            }
            
            // если выбран нейтральный/вражеский юнит

            GiveOrder(selected, cell);
            _deselectRequest.Publish(new DeselectUnitRequest());
        }

        private void GiveOrder(Entity unit, CellCoord target)
        {
            var selection = _selection.Entity;

            var tutorialActive = _tutorial.Exists;
            var tutorial = tutorialActive ? _tutorial.Comp : default;

            if (_plannedAttackStash.Has(selection) && (!tutorialActive || tutorial.allowAttack))
            {
                var attack = _plannedAttackStash.Get(selection);
                _attackDesireStash.Set(unit, new AttackDesireComponent(target, attack.spell));
            }

            if (!_plannedPathStash.Has(selection))
                return;

            var path = _plannedPathStash.Get(selection).path;

            if (path.Count > 1 && (!tutorialActive || tutorial.allowMove))
                _moveUnitRequest.Publish(new MoveUnitRequest(unit, new List<CellCoord>(path)));
        }

        // проверяет можно ли выбрать этого юнита
        private bool IsAvailableUnit(CellCoord cell, out Entity unit) => 
            GridData.TryGetUnit(_grid.Comp, _unitStash, cell, out unit, out var side)
            && side == TeamSide.Player
            && !_busyTag.Has(unit)
            && CanAction(unit);

        private bool CanAction(Entity unit)
        {
            if (_speedStash.Get(unit).currentSpeed > 0)
                return true;

            if (!_spellListStash.Has(unit))
                return false;
            
            foreach (var spell in _spellListStash.Get(unit).spellList)
                if (spell != null && !_usedSpells.Comp.usedSpells.Contains(spell))
                    return true;
            
            return false;
        }

        public void Dispose() { }
    }
}