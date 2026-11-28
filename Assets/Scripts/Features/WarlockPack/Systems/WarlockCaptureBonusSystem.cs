using Configs;
using Features.BattlePack;
using Features.BuffPack.Components;
using Features.BuffPack.Requests;
using Features.ControlPointPack.Components;
using Features.ControlPointPack.Events;
using Features.DamagePack;
using Features.UnitPack.Components;
using Global;
using Scellecs.Morpeh;

namespace Features.WarlockPack.Systems
{
    public class WarlockCaptureBonusSystem : ISystem
    {
        public World World { get; set; }

        private Filter _controlPointFilter;
        private Filter _unitFilter;
        
        private Singletone<BattleComponent> _battle;
        
        private Stash<ControlPointComponent> _controlPointStash;
        private Stash<DamageComponent> _damageStash;
        
        private Request<ApplyBuffRequest> _applyBuffRequest;
        
        private Event<BattleEvent> _battleEvent;
        private Event<ControlPointChangedEvent> _controlPointChangedEvent;
        
        private WarlockInteractData _warlockData;

        private bool _isUsed; //todo если нужно будет прокать ивент несколько раз, нужно будет переделать 

        public void OnAwake()
        {
            _controlPointFilter = World.Filter.With<ControlPointComponent>().Build();
            
            _unitFilter = World.Filter.
                With<UnitComponent>().
                Without<DeadTag>().
                Build();
            
            _battle = new Singletone<BattleComponent>(World);
            
            _controlPointStash = World.GetStash<ControlPointComponent>();
            
            _battleEvent = World.GetEvent<BattleEvent>();
            _controlPointChangedEvent = World.GetEvent<ControlPointChangedEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isUsed)
                return;
            
            if (_warlockData != null && !_warlockData.hasControlPointInteract)
                return;
            
            foreach (var _ in _battleEvent.publishedChanges)
            {
                _warlockData = _battle.Comp.warlockData;
            }

            foreach (var _ in _battleEvent.publishedChanges)
            {
                bool isCapturedByPlayer = true;
                
                foreach (var point in _controlPointFilter)
                {
                    ref var pointComp = ref _controlPointStash.Get(point);

                    if (pointComp.teamSide != TeamSide.Player)
                    {
                        isCapturedByPlayer = false;
                        break;
                    }
                }
                
                if (!isCapturedByPlayer)
                    continue;
                
                Interact();
            }
        }

        private void Interact()
        {
            
        }
    
        public void Dispose() {}
    }
}
