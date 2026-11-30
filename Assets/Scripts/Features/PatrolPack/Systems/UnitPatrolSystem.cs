using Features.PatrolPack.Components;
using Features.UnitPack.Systems;
using Scellecs.Morpeh;

namespace Features.PatrolPack.Systems
{
    public sealed class UnitPatrolSystem : ISystem
    {
        public World World { get; set; }

        private Filter _filter;
        private Stash<UnitPatrolComponent> _patrolStash;

        public void OnAwake()
        {
            _filter = World.Filter.With<UnitPatrolComponent>().Build();
            _patrolStash = World.GetStash<UnitPatrolComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                ref var component = ref _patrolStash.Get(entity);

                if (component.transform == null)
                {
                    if (component.sequence.isAlive)
                        component.sequence.Stop();
                    continue;
                }

                if (component.sequence.isAlive)
                    continue;

                if (component.points == null || component.points.Count == 0)
                    continue;

                if (component.waitLeft > 0f)
                {
                    component.waitLeft -= deltaTime;
                    continue;
                }

                MoveNext(ref component);

                var target = component.points[component.index];
                target.y = component.baseY;

                component.sequence = UnitAnimationSystem.BuildHopStep(
                    component.transform, component.transform.position, target,
                    component.baseY, component.moveData);

                component.waitLeft = component.waitBetweenHops;
            }
        }

        private static void MoveNext(ref UnitPatrolComponent component)
        {
            if (component.mode == PatrolMode.Circular)
            {
                component.index = (component.index + 1) % component.points.Count;
                return;
            }

            component.index += component.direction;

            if (component.index >= component.points.Count || component.index < 0)
            {
                component.direction = -component.direction;
                component.index += component.direction * 2;
            }
        }

        public void Dispose()
        {
            foreach (var entity in _filter)
            {
                ref var component = ref _patrolStash.Get(entity);
                if (component.sequence.isAlive)
                    component.sequence.Stop();
            }
        }
    }
}
