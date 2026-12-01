using Configs;
using Features.BattlePack;
using Features.ControlPointPack.Components;
using Features.ControlPointPack.Events;
using Features.HealthPack;
using Features.QuickTalkPack.Data;
using Features.QuickTalkPack.Events;
using Features.UnitPack.Components;
using Global;
using Scellecs.Morpeh;

namespace Features.TriggerPack.Systems
{
    public sealed class QuickTalkRelaySystem : ISystem
    {
        public World World { get; set; }

        private Stash<UnitComponent> _unitStash;
        private Stash<ControlPointComponent> _controlPointStash;

        private Event<BattleEvent> _battleEvent;
        private Event<HealthChangedEvent> _healthChangedEvent;
        private Event<ControlPointChangedEvent> _controlPointChangedEvent;
        private Event<QuickTalkTriggerEvent> _triggerEvent;

        public void OnAwake()
        {
            _unitStash = World.GetStash<UnitComponent>();
            _controlPointStash = World.GetStash<ControlPointComponent>();

            _battleEvent = World.GetEvent<BattleEvent>();
            _healthChangedEvent = World.GetEvent<HealthChangedEvent>();
            _controlPointChangedEvent = World.GetEvent<ControlPointChangedEvent>();
            _triggerEvent = World.GetEvent<QuickTalkTriggerEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _battleEvent.publishedChanges)
                Fire(QuickTalkTrigger.BattleStarted);

            foreach (var evt in _controlPointChangedEvent.publishedChanges)
            {
                if (World.IsDisposed(evt.controlPoint) || !_controlPointStash.Has(evt.controlPoint))
                    continue;

                if (_controlPointStash.Get(evt.controlPoint).teamSide == TeamSide.Player)
                    Fire(QuickTalkTrigger.PointCaptured);
            }

            var enemyKills = 0;

            foreach (var evt in _healthChangedEvent.publishedChanges)
            {
                if (evt.newAmount > 0 || World.IsDisposed(evt.entity) || !_unitStash.Has(evt.entity))
                    continue;

                var teamSide = _unitStash.Get(evt.entity).teamSide;

                if (teamSide == TeamSide.Enemy)
                {
                    Fire(QuickTalkTrigger.EnemyKilled);
                    enemyKills++;
                }
                else if (teamSide == TeamSide.Player)
                {
                    Fire(QuickTalkTrigger.HeroDied);
                }
            }

            if (enemyKills >= 2)
                Fire(QuickTalkTrigger.MultiKill);
        }

        private void Fire(QuickTalkTrigger trigger)
        {
            _triggerEvent.NextFrame(new QuickTalkTriggerEvent(trigger));
        }

        public void Dispose() { }
    }
}
