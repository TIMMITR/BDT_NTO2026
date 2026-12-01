using System.Collections.Generic;
using Features.GridPack.Data;
using PrimeTween;
using Scellecs.Morpeh;

namespace Features.UnitPack.Components
{
    public struct UnitAnimationComponent : IComponent
    {
        public List<CellCoord> points;
        public bool isSlide;
        
        public int index;
        public Sequence sequence;
        public bool isStepPlaying;
        public float stepWait;

        public UnitAnimationComponent(List<CellCoord> points, bool isSlide)
        {
            this.points = points;
            this.isSlide = isSlide;

            index = 1;
            sequence = default;
            isStepPlaying = false;
            stepWait = 0f;
        }
    }
}
