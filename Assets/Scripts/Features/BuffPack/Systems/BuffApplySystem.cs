using System.Collections.Generic;
using Features.BuffPack.Components;
using Features.BuffPack.Requests;
using Scellecs.Morpeh;

namespace Features.BuffPack.Systems
{
    public sealed class BuffApplySystem : ISystem
    {
        public World World { get; set; }

        private Stash<BuffComponent> _buffStash;

        private Request<ApplyBuffRequest> _applyBuffRequest;
        public void OnAwake()
        {
            _buffStash = World.GetStash<BuffComponent>();

            _applyBuffRequest = World.GetRequest<ApplyBuffRequest>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var request in _applyBuffRequest.Consume())
            {
                if (World.IsDisposed(request.entity))
                    continue;

                BuffStatApplier.Apply(World, request.entity, request.stat, request.amount);
                
                if (request.stat != BuffStatType.Health) // Health - одноразовое, поэтому хранить не нужно
                    Save(request.entity, request);
            }
        }

        private void Save(Entity entity, ApplyBuffRequest request)
        { 
            var component = _buffStash.Has(entity)
                ? _buffStash.Get(entity)
                : new BuffComponent{buffs = new List<ActiveBuff>()};

            component.buffs.Add(new ActiveBuff
            {
                stat = request.stat,
                amount = request.amount,
                remainingTurns = request.duration
            });

            _buffStash.Set(entity, component);
        }

        public void Dispose() { }
    }
}