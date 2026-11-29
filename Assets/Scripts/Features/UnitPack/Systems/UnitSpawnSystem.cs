using Configs;
using Features.DamagePack;
using Features.GridPack;
using Features.GridPack.Components;
using Features.HealthPack;
using Features.MeshPack;
using Features.MeshPack.Components;
using Features.MeshPack.Views;
using Features.SpeedPack;
using Features.SpellPack.Components;
using Features.TransformPack;
using Features.UnitPack.Components;
using Features.UnitPack.Requests;
using Global;
using PrimeTween;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.UnitPack.Systems
{
    public sealed class UnitSpawnSystem : ISystem 
    {
        public World World { get; set; }

        private Filter _gridFilter;
        
        private Stash<SpellDataComponent> _spellStash;
        private Stash<SpellListComponent> _spellListStash;
        
        private Stash<GridComponent> _gridStash;
        private Stash<TransformComponent> _transformStash;
        private Stash<UnitComponent> _unitStash;
        private Stash<CellTileComponent> _tileStash;
        private Stash<CellPositionComponent> _positionStash;
        private Stash<MeshRendererComponent> _meshRendererStash;
        private Stash<UnitMaterialsComponent> _unitMaterialsStash;
        
        private Stash<HealthComponent> _healthStash;
        private Stash<DefenceComponent> _defenceStash;
        private Stash<DamageComponent> _damageStash;
        private Stash<SpeedComponent> _speedStash;
        private Stash<BaseTag> _baseTagStash;
        
        private Request<UnitSpawnRequest> _request;

        private readonly WorldSettingsSo _settings;
        private int _spawnIndex;

        public UnitSpawnSystem(WorldSettingsSo settings)
        {
            _settings = settings;
        }

        public void OnAwake()
        {
            _gridFilter = World.Filter.With<GridComponent>().Build();
            
            _gridStash = World.GetStash<GridComponent>();
            _transformStash = World.GetStash<TransformComponent>();
            _unitStash = World.GetStash<UnitComponent>();
            _tileStash = World.GetStash<CellTileComponent>();
            _positionStash = World.GetStash<CellPositionComponent>();
            _meshRendererStash = World.GetStash<MeshRendererComponent>();
            _unitMaterialsStash = World.GetStash<UnitMaterialsComponent>();
            
            _healthStash = World.GetStash<HealthComponent>();
            _defenceStash = World.GetStash<DefenceComponent>();
            _damageStash = World.GetStash<DamageComponent>();
            _speedStash = World.GetStash<SpeedComponent>();
            _baseTagStash = World.GetStash<BaseTag>();
            
            _spellStash = World.GetStash<SpellDataComponent>();
            _spellListStash = World.GetStash<SpellListComponent>();
            
            _request = World.GetRequest<UnitSpawnRequest>();
        }

        public void OnUpdate(float deltaTime)
        {
            _spawnIndex = 0;

            foreach (var request in _request.Consume())
            {
                Entity gridEntity = _gridFilter.First();
                ref var gridComp = ref _gridStash.Get(gridEntity);
                
                var cellCoord = request.cellCoord;
                var unitConfig = request.unitConfig;

                if (unitConfig == null)
                {
                    if (request.isBlocked && gridComp.cells.TryGetValue(cellCoord, out var tile))
                        _tileStash.Get(tile).blocked = true;
 
                    continue;
                }
                
                var spawnPos = gridComp.ToWorldCoord(cellCoord);
                spawnPos.y = unitConfig.PosY;

                var startPos = GetFlyStartPos(spawnPos, unitConfig.TeamSide);

                Entity newUnit = World.CreateEntity();
                var unitObj = Object.Instantiate(unitConfig.Prefab, startPos, Quaternion.Euler(0f, unitConfig.SpawnRotationY, 0f));
                PlayFlyIn(unitObj.transform, startPos, spawnPos, _spawnIndex * _settings.spawnAnimation.staggerDelay);
                _spawnIndex++;
                var mr = unitObj.GetComponent<MeshRenderer>();
                
                _meshRendererStash.Add(newUnit, new MeshRendererComponent { value = mr });

                var materialsView = unitObj.GetComponentInChildren<UnitMaterialsView>();
                if (materialsView != null)
                    _unitMaterialsStash.Add(newUnit, new UnitMaterialsComponent { view = materialsView });
                _transformStash.Add(newUnit, new TransformComponent { value = unitObj.transform });

                var spells = unitConfig.SpellList;

                if (spells.Count > 0)
                {
                    _spellListStash.Add(newUnit, new SpellListComponent(spells));
                    
                    if (unitConfig.TeamSide == TeamSide.Enemy)
                        _spellStash.Add(newUnit, new SpellDataComponent(spells[0]));
                }
                
                ApplyUnitComponents(newUnit, unitConfig);

                if (request.isBase)
                    _baseTagStash.Add(newUnit);
                
                GridOccupancy.Place(ref gridComp, _tileStash, _positionStash, newUnit, cellCoord, request.isBlocked);
            }
        }

        private Vector3 GetFlyStartPos(in Vector3 target, TeamSide teamSide)
        {
            var anim = _settings.spawnAnimation;
            var flyDirection = teamSide == TeamSide.Player ? anim.playerFlyDirection : anim.enemyFlyDirection;

            if (flyDirection.sqrMagnitude < 0.0001f)
                flyDirection = Vector2.up;

            var angle = Random.Range(-anim.directionSpread, anim.directionSpread) * Mathf.Deg2Rad;
            var cos = Mathf.Cos(angle);
            var sin = Mathf.Sin(angle);
            var dir = new Vector3(
                flyDirection.x * cos - flyDirection.y * sin,
                0f,
                flyDirection.x * sin + flyDirection.y * cos).normalized;

            return target + dir * anim.distance + Vector3.up * anim.height;
        }

        private void PlayFlyIn(Transform tr, Vector3 from, Vector3 to, float startDelay)
        {
            var anim = _settings.spawnAnimation;

            Tween.Custom(new Vector2(from.x, from.z), new Vector2(to.x, to.z), anim.duration, v =>
            {
                if (tr == null)
                    return;

                var pos = tr.position;
                pos.x = v.x;
                pos.z = v.y;
                tr.position = pos;
            }, anim.ease, startDelay: startDelay, useUnscaledTime: true);

            Tween.PositionY(tr, from.y, to.y, anim.duration, anim.dropEase,
                startDelay: startDelay, useUnscaledTime: true);
        }

        private void ApplyUnitComponents(Entity unit, UnitConfig config)
        {
            var stats = config.Stats;
            
            _unitStash.Add(unit, new UnitComponent(config.Name, config.Class, config.TeamSide, config.PosY, config.UnitImage));
            
            _healthStash.Add(unit, new HealthComponent(stats.maxHealth));
            _defenceStash.Add(unit, new DefenceComponent{currentDefence = stats.defence});
            _damageStash.Add(unit, new DamageComponent{multiplier = stats.multiplier});
            _speedStash.Add(unit, new SpeedComponent(stats.moveSpeed));
        }

        public void Dispose() { }
    }
}