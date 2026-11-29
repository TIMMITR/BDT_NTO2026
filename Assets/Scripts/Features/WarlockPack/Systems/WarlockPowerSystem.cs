using Configs;
using Features.BattlePack;
using Features.BuffPack.Requests;
using Features.QuickTalkPack.Events;
using Features.UnitPack.Components;
using Global;
using Scellecs.Morpeh;

namespace Features.WarlockPack.Systems
{
    public class WarlockEmpowerSystem : ISystem
    {
        public World World { get; set; }

        private Filter _unitFilter;

        private Singletone<BattleComponent> _battle;

        private Stash<UnitComponent> _unitStash;

        private Request<ApplyBuffRequest> _applyBuffRequest;

        private Event<QuickTalkTriggerEvent> _quickTalkTriggerEvent;
        private Event<BattleEvent> _battleEvent;

        private WarlockInteractData _warlockData;
        private int _initialEnemyCount;
        private bool _isUsed;

        public void OnAwake()
        {
            _unitFilter = World.Filter.
                With<UnitComponent>().
                Without<DeadTag>().
                Build();

            _battle = new Singletone<BattleComponent>(World);

            _unitStash = World.GetStash<UnitComponent>();

            _applyBuffRequest = World.GetRequest<ApplyBuffRequest>();

            _quickTalkTriggerEvent = World.GetEvent<QuickTalkTriggerEvent>();
            _battleEvent = World.GetEvent<BattleEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _battleEvent.publishedChanges)
            {
                _warlockData = _battle.Comp.warlockData;
                _initialEnemyCount = CountAliveEnemies();
                _isUsed = false;
            }

            if (_isUsed)
                return;

            if (_warlockData != null && !_warlockData.hasPowerInteract)
                return;

            var aliveEnemies = CountAliveEnemies();

            if (aliveEnemies <= 0 || aliveEnemies >= _initialEnemyCount * 0.5f)
                return;

            Interact();
        }

        private void Interact()
        {
            _quickTalkTriggerEvent.NextFrame(new QuickTalkTriggerEvent(_warlockData.empowerTalk.Trigger));

            foreach (var unit in _unitFilter)
            {
                if (_unitStash.Get(unit).teamSide != TeamSide.Enemy)
                    continue;

                _applyBuffRequest.Publish(new ApplyBuffRequest(unit, BuffStatType.Damage, _warlockData.empowerDamage));
                _applyBuffRequest.Publish(new ApplyBuffRequest(unit, BuffStatType.MaxHealth, _warlockData.empowerHealth));
            }

            _isUsed = true;
        }

        private int CountAliveEnemies()
        {
            var count = 0;
            
            foreach (var unit in _unitFilter)
                if (_unitStash.Get(unit).teamSide == TeamSide.Enemy)
                    count++;
            
            return count;
        }

        public void Dispose() {}
    }
}