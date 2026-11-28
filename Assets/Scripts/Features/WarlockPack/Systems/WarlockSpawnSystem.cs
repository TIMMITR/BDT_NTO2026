using Configs;
using Features.BattlePack;
using Features.CalcPack;
using Features.GridPack.Components;
using Features.GridPack.Data;
using Features.HealthPack;
using Features.QuickTalkPack.Events;
using Features.UnitPack.Requests;
using Global;
using Scellecs.Morpeh;

namespace Features.WarlockPack.Systems
{
    public class WarlockSpawnSystem : ISystem
    {
        public World World { get; set; }

        private Filter _baseFilter;

        private Singletone<BattleComponent> _battle;
        private Singletone<GridComponent> _grid;

        private Stash<HealthComponent> _healthStash;
        private Stash<CellPositionComponent> _positionStash;
        private Stash<CellTileComponent> _tileStash;

        private Request<UnitSpawnRequest> _spawnRequest;

        private Event<QuickTalkTriggerEvent> _quickTalkTriggerEvent;
        private Event<BattleEvent> _battleEvent;
        private Event<HealthChangedEvent> _healthChangedEvent;

        private WarlockInteractData _warlockData;
        private bool _isUsed;

        public void OnAwake()
        {
            _baseFilter = World.Filter.With<BaseTag>().Build();

            _battle = new Singletone<BattleComponent>(World);
            _grid = new Singletone<GridComponent>(World);

            _healthStash = World.GetStash<HealthComponent>();
            _positionStash = World.GetStash<CellPositionComponent>();
            _tileStash = World.GetStash<CellTileComponent>();

            _spawnRequest = World.GetRequest<UnitSpawnRequest>();

            _quickTalkTriggerEvent = World.GetEvent<QuickTalkTriggerEvent>();
            _battleEvent = World.GetEvent<BattleEvent>();
            _healthChangedEvent = World.GetEvent<HealthChangedEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _battleEvent.publishedChanges)
            {
                _warlockData = _battle.Comp.warlockData;
                _isUsed = false;
            }

            if (_isUsed)
                return;

            if (_warlockData != null && !_warlockData.hasSpawnInteract)
                return;

            if (_baseFilter.IsEmpty())
                return;

            var baseEntity = _baseFilter.First();

            foreach (var evt in _healthChangedEvent.publishedChanges)
            {
                if (evt.entity != baseEntity)
                    continue;

                var max = _healthStash.Get(baseEntity).maxHealth;

                if (evt.newAmount >= max * _warlockData.baseHpMultiplier)
                    continue;

                Interact(baseEntity);
                return;
            }
        }

        private void Interact(Entity baseEntity)
        {
            _quickTalkTriggerEvent.NextFrame(new QuickTalkTriggerEvent(_warlockData.spawnTalk.Trigger));

            var baseCoord = _positionStash.Get(baseEntity).coord;
            ref var grid = ref _grid.Comp;

            var index = 0;
            foreach (var coord in HexMath.GetRing(baseCoord, 1))
            {
                if (index >= _warlockData.spawnUnits.Count)
                    break;
                if (!IsFreeCell(grid, coord))
                    continue;

                _spawnRequest.Publish(new UnitSpawnRequest(coord, _warlockData.spawnUnits[index], false, false));
                index++;
            }

            _isUsed = true;
        }

        private bool IsFreeCell(in GridComponent grid, CellCoord coord)
        {
            if (!grid.cells.TryGetValue(coord, out var tile))
                return false;
            if (grid.takenCells.ContainsKey(coord))
                return false;
            return !_tileStash.Get(tile).blocked;
        }

        public void Dispose() {}
    }
}