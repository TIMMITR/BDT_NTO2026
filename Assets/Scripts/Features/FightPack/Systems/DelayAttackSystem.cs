using System.Collections.Generic;
using Configs;
using Features.FightPack.Components;
using Features.FightPack.Requests;
using Features.GridPack.Components;
using Features.ManaPack;
using Features.SpellPack.Components;
using Features.UnitPack.Components;
using Global;
using Scellecs.Morpeh;

namespace Features.FightPack.Systems
{
    public class DelayAttackSystem : ISystem
    {
        public World World { get; set; }

        private Filter _attackReadyFilter;
        private Filter _usedSpellsFilter;
        
        private Singletone<GridComponent> _grid;
        private Singletone<ManaComponent> _mana;

        private Stash<AttackDesireComponent> _attackDesireStash;
        private Stash<UnitComponent> _unitStash;
        private Stash<CellTileComponent> _cellTileStash;
        private Stash<CellPositionComponent> _positionStash;
        private Stash<UsedSpellsComponent> _usedSpellsStash;
        private Stash<SpellDataComponent> _spellStash;
        private Stash<SpellListComponent> _spellListStash;
        
        private List<Entity> _targets = new();
        
        private Request<ProjectileCastRequest> _projectileCastRequest;
        private Request<ManaChangeRequest> _manaChangeRequest;
        
        public void OnAwake()
        {
            _attackReadyFilter = World.Filter.
                With<AttackDesireComponent>().
                With<UnitComponent>().
                With<CellPositionComponent>().
                Without<UnitAnimationComponent>().
                Build();
            
            _usedSpellsFilter = World.Filter.With<UsedSpellsComponent>().Build();
            
            _grid = new Singletone<GridComponent>(World);
            _mana = new Singletone<ManaComponent>(World);

            _attackDesireStash = World.GetStash<AttackDesireComponent>();
            _unitStash = World.GetStash<UnitComponent>();
            _cellTileStash = World.GetStash<CellTileComponent>();
            _positionStash = World.GetStash<CellPositionComponent>();
            _usedSpellsStash = World.GetStash<UsedSpellsComponent>();
            _spellStash = World.GetStash<SpellDataComponent>();
            _spellListStash = World.GetStash<SpellListComponent>();
            
            _projectileCastRequest = World.GetRequest<ProjectileCastRequest>();
            _manaChangeRequest = World.GetRequest<ManaChangeRequest>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var unit in _attackReadyFilter)
            {
                var attackDesire = _attackDesireStash.Get(unit);
                _attackDesireStash.Remove(unit);
                
                var from = _positionStash.Get(unit).coord;
                var to = attackDesire.target;
                var spell = attackDesire.spellConfig;

                if (!SpellArea.TryAim(_grid.Comp, _cellTileStash, spell, from, to,
                        out var dir))
                    continue;
                
                _targets.Clear();

                var team = _unitStash.Get(unit).teamSide;
                
                if (team == TeamSide.Player)
                {
                    ref var usedComp = ref _usedSpellsStash.Get(_usedSpellsFilter.First());
                    
                    if (usedComp.usedSpells.Contains(spell))
                        continue;
                    
                    if (_mana.Comp.currentMana < spell.manaCost)
                        continue;
                    
                    _manaChangeRequest.Publish(new ManaChangeRequest(-spell.manaCost));
                    usedComp.usedSpells.Add(spell);
 
                    _spellStash.Remove(unit);
 
                    if (_spellListStash.Has(unit))
                    {
                        ref var list = ref _spellListStash.Get(unit);
                        list.currentIndex = -1;
                    }
                }
                
                SpellArea.CollectTargets(_grid.Comp, _unitStash, _cellTileStash, spell, from, to, dir, team, _targets);

                var startPoint = SpellArea.GetStartPoint(spell, from, to);
                List<AttackOrderRequest> attackOrders = new(_targets.Count);
                
                foreach (var target in _targets)
                    attackOrders.Add(new AttackOrderRequest(unit, target, startPoint, spell));
                
                _projectileCastRequest.Publish(new ProjectileCastRequest(from, to, spell, attackOrders));
            }
        }
        
        public void Dispose() { }
    }
}