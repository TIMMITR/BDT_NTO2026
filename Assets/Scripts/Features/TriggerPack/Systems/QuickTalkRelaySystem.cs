using Configs;
using Features.BattlePack;
using Features.ControlPointPack.Components;
using Features.ControlPointPack.Events;
using Features.HealthPack;
using Features.QuickTalkPack.Data;
using Features.QuickTalkPack.Events;
using Features.StatePack.Components;
using Features.StatePack.Events;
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
        private Event<PhaseChangedEvent> _phaseChangedEvent;
        private Event<HealthChangedEvent> _healthChangedEvent;
        private Event<ControlPointChangedEvent> _controlPointChangedEvent;
        private Event<QuickTalkTriggerEvent> _triggerEvent;

        private int _enemyKillsThisTurn;

        public void OnAwake()
        {
            _unitStash = World.GetStash<UnitComponent>();
            _controlPointStash = World.GetStash<ControlPointComponent>();

            _battleEvent = World.GetEvent<BattleEvent>();
            _phaseChangedEvent = World.GetEvent<PhaseChangedEvent>();
            _healthChangedEvent = World.GetEvent<HealthChangedEvent>();
            _controlPointChangedEvent = World.GetEvent<ControlPointChangedEvent>();
            _triggerEvent = World.GetEvent<QuickTalkTriggerEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _battleEvent.publishedChanges)
            {
                _enemyKillsThisTurn = 0;
                Fire(QuickTalkTrigger.BattleStarted);
            }

            foreach (var evt in _phaseChangedEvent.publishedChanges)
            {
                if (evt.phase != TurnPhase.Player || evt.type != TurnType.Start) continue;

                _enemyKillsThisTurn = 0;
            }

            foreach (var evt in _controlPointChangedEvent.publishedChanges)
            {
                if (World.IsDisposed(evt.controlPoint) || !_controlPointStash.Has(evt.controlPoint))
                    continue;

                if (_controlPointStash.Get(evt.controlPoint).teamSide == TeamSide.Player)
                    Fire(QuickTalkTrigger.PointCaptured);
            }

            foreach (var evt in _healthChangedEvent.publishedChanges)
                RelayHealthEvent(evt);
        }

        private void RelayHealthEvent(HealthChangedEvent evt)
        {
            if (evt.newAmount > 0 || World.IsDisposed(evt.entity) || !_unitStash.Has(evt.entity))
                return;

            var teamSide = _unitStash.Get(evt.entity).teamSide;

            if (teamSide == TeamSide.Enemy)
            {
                Fire(QuickTalkTrigger.EnemyKilled);
                if (++_enemyKillsThisTurn == 2)
                    Fire(QuickTalkTrigger.MultiKill);
            }
            else if (teamSide == TeamSide.Player)
            {
                Fire(QuickTalkTrigger.HeroDied);
            }
        }

        private void Fire(QuickTalkTrigger trigger)
        {
            _triggerEvent.NextFrame(new QuickTalkTriggerEvent(trigger));
        }

        public void Dispose() { }
    }
}
