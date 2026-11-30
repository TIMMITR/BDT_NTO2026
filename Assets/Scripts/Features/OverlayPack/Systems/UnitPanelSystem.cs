using Configs;
using Features.BattlePack;
using Features.CellSelectionPack.Requests;
using Features.HealthPack;
using Features.OverlayPack.Views;
using Features.SpeedPack;
using Features.UnitPack.Components;
using Scellecs.Morpeh;

namespace Features.OverlayPack.Systems
{
    public sealed class UnitPanelSystem : ISystem
    {
        public World World { get; set; }

        private readonly PickUnitsPanelView _view;

        private Filter _unitFilter;
        private Stash<UnitComponent> _unitStash;
        private Stash<HealthComponent> _healthStash;
        private Stash<DefenceComponent> _defenceStash;
        private Stash<SpeedComponent> _speedStash;
        private Request<SelectUnitRequest> _selectUnitRequest;
        private Event<BattleEvent> _battleEvent;

        private Entity[] _units;
        private bool[] _occupiedSlots;

        public UnitPanelSystem(PickUnitsPanelView view)
        {
            _view = view;
        }

        public void OnAwake()
        {
            _unitFilter = World.Filter.With<UnitComponent>().Build();
            _unitStash = World.GetStash<UnitComponent>();
            _healthStash = World.GetStash<HealthComponent>();
            _defenceStash = World.GetStash<DefenceComponent>();
            _speedStash = World.GetStash<SpeedComponent>();
            _selectUnitRequest = World.GetRequest<SelectUnitRequest>();
            _battleEvent = World.GetEvent<BattleEvent>();

            _units = new Entity[_view.Capacity];
            _occupiedSlots = new bool[_view.Capacity];

            _view.unitClicked += OnUnitClicked;
            _view.ClearBindings();
        }

        public void OnUpdate(float deltaTime)
        {
            ResetOnBattleStart();
            RemoveDestroyedUnits();
            RegisterNewUnits();
            UpdateStats();
        }

        private void ResetOnBattleStart()
        {
            var reset = false;
            foreach (var _ in _battleEvent.publishedChanges)
                reset = true;

            if (!reset)
                return;

            for (var i = 0; i < _units.Length; i++)
            {
                _units[i] = default;
                _occupiedSlots[i] = false;
            }

            _view.ClearBindings();
        }

        private void UpdateStats()
        {
            for (var i = 0; i < _units.Length; i++)
            {
                if (!_occupiedSlots[i])
                    continue;

                var unit = _units[i];
                var unitComp = _unitStash.Get(unit);
                var health = _healthStash.Get(unit);
                var defence = _defenceStash.Get(unit);
                var speed = _speedStash.Get(unit);
                _view.UpdateStats(
                    unitComp.unitImage,
                    i,
                    health.currentHealth,
                    health.maxHealth,
                    defence.currentDefence,
                    speed.currentSpeed,
                    speed.maxSpeed);
            }
        }

        private void RemoveDestroyedUnits()
        {
            for (var i = 0; i < _units.Length; i++)
            {
                if (!_occupiedSlots[i])
                    continue;

                if (!World.IsDisposed(_units[i]) && _unitStash.Has(_units[i]))
                    continue;

                _units[i] = default;
                _occupiedSlots[i] = false;
                _view.SetDead(i);
            }
        }

        private void RegisterNewUnits()
        {
            foreach (var unit in _unitFilter)
            {
                if (_unitStash.Get(unit).teamSide != TeamSide.Player || IsRegistered(unit))
                    continue;

                var slot = FindFreeSlot();
                if (slot < 0)
                    return;

                _units[slot] = unit;
                _occupiedSlots[slot] = true;
                _view.SetAlive(slot);
            }
        }

        private bool IsRegistered(Entity unit)
        {
            for (var i = 0; i < _units.Length; i++)
            {
                if (_occupiedSlots[i] && _units[i] == unit)
                    return true;
            }

            return false;
        }

        private int FindFreeSlot()
        {
            for (var i = 0; i < _occupiedSlots.Length; i++)
            {
                if (!_occupiedSlots[i])
                    return i;
            }

            return -1;
        }

        private void OnUnitClicked(int slot)
        {
            if (slot < 0 || slot >= _units.Length || !_occupiedSlots[slot])
                return;

            var unit = _units[slot];
            if (World.IsDisposed(unit) || !_unitStash.Has(unit))
                return;
            
            _selectUnitRequest.Publish(new SelectUnitRequest(unit));
        }

        public void Dispose()
        {
            if (_view == null)
                return;

            _view.unitClicked -= OnUnitClicked;
            _view.ClearBindings();
        }
    }
}
