using Configs;
using Features.HealthPack;
using Features.InputPack.Requests;
using Features.QuickTalkPack.Data;
using Features.QuickTalkPack.Events;
using Features.StatePack.Events;
using Scellecs.Morpeh;

namespace Features.TriggerPack.Systems
{
    public sealed class VireteBoredSystem : ISystem
    {
        public World World { get; set; }

        private Event<LmbStartEvent> _lmbStartEvent;
        private Event<PhaseChangedEvent> _phaseChangedEvent;
        private Event<HealthChangedEvent> _healthChangedEvent;
        private Event<QuickTalkTriggerEvent> _triggerEvent;

        private readonly WorldSettingsSo _settings;
        private float _idleTimer;

        public VireteBoredSystem(WorldSettingsSo settings)
        {
            _settings = settings;
        }

        public void OnAwake()
        {
            _lmbStartEvent = World.GetEvent<LmbStartEvent>();
            _phaseChangedEvent = World.GetEvent<PhaseChangedEvent>();
            _healthChangedEvent = World.GetEvent<HealthChangedEvent>();
            _triggerEvent = World.GetEvent<QuickTalkTriggerEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            _idleTimer += deltaTime;

            if (_lmbStartEvent.publishedChanges.length > 0 ||
                _phaseChangedEvent.publishedChanges.length > 0 ||
                _healthChangedEvent.publishedChanges.length > 0)
                _idleTimer = 0f;

            if (_idleTimer < _settings.vireteBoredIdleSeconds) return;

            _idleTimer = 0f;
            _triggerEvent.NextFrame(new QuickTalkTriggerEvent(QuickTalkTrigger.VireteBored));
        }

        public void Dispose() { }
    }
}
