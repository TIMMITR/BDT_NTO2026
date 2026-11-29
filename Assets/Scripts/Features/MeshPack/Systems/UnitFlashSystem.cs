using Configs;
using Features.HealthPack;
using Features.MeshPack.Components;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.MeshPack.Systems
{
    public sealed class UnitFlashSystem : ISystem
    {
        public World World { get; set; }

        private readonly WorldSettingsSo _worldSettings;

        private Filter _flashFilter;

        private Stash<UnitMaterialsComponent> _unitMaterialsStash;
        private Stash<UnitFlashComponent> _flashStash;

        private Event<HealthChangedEvent> _healthChangedEvent;

        public UnitFlashSystem(WorldSettingsSo worldSettings)
        {
            _worldSettings = worldSettings;
        }

        public void OnAwake()
        {
            _flashFilter = World.Filter.With<UnitFlashComponent>().Build();

            _unitMaterialsStash = World.GetStash<UnitMaterialsComponent>();
            _flashStash = World.GetStash<UnitFlashComponent>();

            _healthChangedEvent = World.GetEvent<HealthChangedEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var evt in _healthChangedEvent.publishedChanges)
            {
                if (evt.delta == 0 || World.IsDisposed(evt.entity) || !_unitMaterialsStash.Has(evt.entity))
                    continue;

                _flashStash.Set(evt.entity, new UnitFlashComponent
                {
                    timer = 0f,
                    duration = _worldSettings.unitFlashDuration,
                    flashColor = evt.delta < 0 ? _worldSettings.unitHitColor : _worldSettings.unitHealColor
                });
            }

            foreach (var entity in _flashFilter)
            {
                if (World.IsDisposed(entity) || !_unitMaterialsStash.Has(entity))
                    continue;

                ref var flash = ref _flashStash.Get(entity);
                flash.timer += deltaTime;

                var t = Mathf.Clamp01(flash.timer / flash.duration);
                _unitMaterialsStash.Get(entity).view.SetColorLerp(flash.flashColor, t);

                if (t >= 1f)
                    _flashStash.Remove(entity);
            }
        }

        public void Dispose() { }
    }
}
