using Configs;
using Features.BattlePack;
using Features.BuffPack.Requests;
using Features.HealthPack;
using Features.QuickTalkPack.Events;
using Global;
using Scellecs.Morpeh;

namespace Features.WarlockPack.Systems
{
    public class WarlockArmorSystem : ISystem
    {
        public World World { get; set; }

        private Filter _baseFilter;

        private Singletone<BattleComponent> _battle;

        private Stash<HealthComponent> _healthStash;

        private Request<ApplyBuffRequest> _applyBuffRequest;

        private Event<QuickTalkTriggerEvent> _quickTalkTriggerEvent;
        private Event<BattleEvent> _battleEvent;
        private Event<HealthChangedEvent> _healthChangedEvent;

        private WarlockInteractData _warlockData;
        private bool _isUsed;

        public void OnAwake()
        {
            _baseFilter = World.Filter.With<BaseTag>().Build();

            _battle = new Singletone<BattleComponent>(World);

            _healthStash = World.GetStash<HealthComponent>();

            _applyBuffRequest = World.GetRequest<ApplyBuffRequest>();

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

            if (_warlockData != null && !_warlockData.hasBaseInteract)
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
            _quickTalkTriggerEvent.NextFrame(new QuickTalkTriggerEvent(_warlockData.armorTalk.Trigger));

            _applyBuffRequest.Publish(new ApplyBuffRequest(
                baseEntity, BuffStatType.Defence, _warlockData.armorAmount, _warlockData.baseBuffDuration));

            _isUsed = true;
        }

        public void Dispose() {}
    }
}