using System.Collections.Generic;
using Configs;
using Features.PatrolPack.Components;
using Scellecs.Morpeh.Providers;
using UnityEngine;

namespace Features.PatrolPack
{
    public class UnitPatrolAuthoring : MonoProvider<UnitPatrolComponent>
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private PatrolMode mode = PatrolMode.Circular;
        [SerializeField] private float waitBetweenHops = 0.4f;
        [SerializeField] private AnimationData moveData = new();

        private void Start()
        {
            ref var component = ref GetData();
            component.transform = transform;
            component.baseY = transform.position.y;
            component.mode = mode;
            component.moveData = moveData;
            component.waitBetweenHops = waitBetweenHops;
            component.index = -1;
            component.direction = 1;
            component.waitLeft = 0f;

            component.points = new List<Vector3>(waypoints.Length);
            foreach (var waypoint in waypoints)
                if (waypoint != null)
                    component.points.Add(waypoint.position);
        }
    }
}
