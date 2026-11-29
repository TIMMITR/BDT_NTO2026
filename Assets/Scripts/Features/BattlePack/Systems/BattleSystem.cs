using Features.ControlPointPack.Requests;
using Features.GamePack;
using Features.GridPack.Components;
using Features.GridPack.Data;
using Features.UnitPack.Requests;
using Global;
using Scellecs.Morpeh;

namespace Features.BattlePack.Systems
{
    public sealed class BattleSystem : ISystem
    {
        public World World { get; set; }

        private Filter _battleFilter;
        
        private Singletone<GridComponent> _grid;
        
        private Stash<BattleComponent> _battleStash;
        private Stash<CellTileComponent> _tileStash;
        
        private Request<BattleRequest> _battleRequest; 
        private Request<UnitSpawnRequest> _unitSpawnRequest;
        private Request<SpawnControlPointRequest> _spawnControlPointRequest;
        
        private Event<BattleEvent> _battleEvent;
        
        private readonly GamePlan _gamePlan;

        public BattleSystem(GamePlan gamePlan)
        {
            _gamePlan = gamePlan;
        }
        
        public void OnAwake()
        {
            _battleFilter = World.Filter.With<BattleComponent>().Build();
            
            _grid = new Singletone<GridComponent>(World);
            
            _battleStash = World.GetStash<BattleComponent>();
            _tileStash = World.GetStash<CellTileComponent>();
            
            _battleRequest = World.GetRequest<BattleRequest>();
            _unitSpawnRequest =  World.GetRequest<UnitSpawnRequest>();
            _spawnControlPointRequest = World.GetRequest<SpawnControlPointRequest>();
            
            _battleEvent = World.GetEvent<BattleEvent>();
            
            StartFirstBattle();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var request in _battleRequest.Consume())
            {
                if (request.id < 0 || request.id > _gamePlan.BattleSets.Count)
                    continue;

                var battle = _battleFilter.First();
                var newBattle = _gamePlan.BattleSets[request.id];
                var plan = newBattle.battlePlan;
                var afterStory = newBattle.storyTalkAfterBattle;
                var defeatStory = newBattle.storyTalkAfterDefeat;
                var warlockData = plan.EnemyConfig.warlockInteract;
                
                _battleStash.Set(battle, new BattleComponent(plan, defeatStory, afterStory, warlockData, request.id));
                
                ClearGrid();
                
                foreach (var tile in plan.Units)
                {
                    _unitSpawnRequest.Publish(new UnitSpawnRequest
                    (
                        new CellCoord(tile.q, tile.r),
                        tile.unitConfig,
                        tile.blocked,
                        false
                    ));
                }

                foreach (var controlPoint in plan.ControlPoints)
                {
                    _spawnControlPointRequest.Publish(new SpawnControlPointRequest
                    (
                        controlPoint.config,
                        new CellCoord(controlPoint.q, controlPoint.r)
                    ));
                }

                _unitSpawnRequest.Publish(new UnitSpawnRequest
                (
                    new CellCoord(plan.BaseCoordQ, plan.BaseCoordR),
                    plan.BaseConfig,
                    true,
                    true
                ));    
                
                _battleEvent.NextFrame(new BattleEvent()); // начинается бой
                
                break;
            }
        }

        private void ClearGrid()
        {
            _grid.Comp.takenCells.Clear();

            foreach (var tileEntity in _grid.Comp.cells.Values)
                _tileStash.Get(tileEntity).blocked = false;
        }

        private void StartFirstBattle()
        {
            var battle = _gamePlan.BattleSets[0];
            var plan = battle.battlePlan;
            var afterStory = battle.storyTalkAfterBattle;
            var defeatStory = battle.storyTalkAfterDefeat;
            var warlockData = plan.EnemyConfig.warlockInteract;
            
            _battleStash.Add(World.CreateEntity(), new BattleComponent(plan, defeatStory, afterStory, warlockData, 0));
            _battleRequest.Publish(new BattleRequest{id = 0}, allowNextFrame: true);
        }

        public void Dispose() { }
    }
}