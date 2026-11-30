using System.Collections.Generic;
using Configs;
using PrimeTween;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.PatrolPack.Components
{
    public struct UnitPatrolComponent : IComponent
    {
        public Transform transform;
        public List<Vector3> points;
        public PatrolMode mode;
        public float waitBetweenHops;
        public AnimationData moveData;

        public int index;
        public int direction;
        public float waitLeft;
        public float baseY;
        public Sequence sequence;
    }

    public enum PatrolMode
    {
        PingPong,
        Circular
    }
}
