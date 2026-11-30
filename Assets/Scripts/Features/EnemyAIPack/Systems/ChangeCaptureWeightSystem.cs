using Configs;
using Features.ControlPointPack.Components;
using Features.ControlPointPack.Events;
using Features.EnemyAIPack.Requests;
using Scellecs.Morpeh;

namespace Features.EnemyAIPack.Systems
{
    public class ChangeCaptureWeightSystem : ISystem
    {
        public World World { get; set; }

        private Stash<ControlPointComponent> _controlPointStash;
        
        private Request<ChangeWeightRequest> _changeWeightRequest;
        
        private Event<ControlPointChangedEvent> _controlPointChangedEvent;

        public void OnAwake()
        {
            _controlPointStash = World.GetStash<ControlPointComponent>();
            
            _changeWeightRequest = World.GetRequest<ChangeWeightRequest>();
            
            _controlPointChangedEvent = World.GetEvent<ControlPointChangedEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var evt in _controlPointChangedEvent.publishedChanges)
            {
                if (World.IsDisposed(evt.controlPoint) || !_controlPointStash.Has(evt.controlPoint))
                    continue;

                if (_controlPointStash.Get(evt.controlPoint).teamSide != TeamSide.Player)
                    continue;

                _changeWeightRequest.Publish(
                    new ChangeWeightRequest(EnemyAIAction.Capture, ChangeWeightType.Increase),
                    allowNextFrame: true);
            }
        }
        
        public void Dispose() { }
    }
}
