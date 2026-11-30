using System;
using Features.InputPack.Requests;
using Features.RaycastPack;
using Features.StoryPack.Requests;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.ButtonsPack
{
    public sealed class ButtonsSystem : ISystem
    {
        public World World { get; set; }

        private Filter _filter;
        private Stash<RaycastComponent> _raycastStash;
        private Request<StoryPlayRequest> _storyRequest;
        
        private Event<LmbStartEvent> _lmbStartRequest;
        
        private readonly string _gameSceneName;
        public ButtonsSystem(string gameSceneName)
        {
            _gameSceneName = gameSceneName;
        }
        public void OnAwake()
        {
            _filter = World.Filter.With<RaycastComponent>().Build();
            _raycastStash = World.GetStash<RaycastComponent>();
            _storyRequest = World.GetRequest<StoryPlayRequest>();
            _lmbStartRequest = World.GetEvent<LmbStartEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _lmbStartRequest.publishedChanges)
            {
                ref var raycastComponent = ref _raycastStash.Get(_filter.First());
                
                if (!raycastComponent.hasHit) 
                    continue;
                
                var buttonView = raycastComponent.hitCollider.gameObject.GetComponent<ButtonView>();
                if (buttonView != null)
                {
                    switch (buttonView.type)
                    {
                        case ButtonType.Start:
                            _storyRequest.Publish(new StoryPlayRequest
                            {
                                sceneName = _gameSceneName
                            });
                            break;
                        case ButtonType.Exit:
                            Application.Quit();
                            break;
                        case ButtonType.Setting:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }
            }
            
        }

        public void Dispose() { }
    }
}