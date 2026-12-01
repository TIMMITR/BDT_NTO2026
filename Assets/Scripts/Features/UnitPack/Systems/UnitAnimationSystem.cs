using Features.GridPack.Components;
using Features.TransformPack;
using Features.UnitPack.Components;
using Features.UnitPack.Events;
using Global;
using PrimeTween;
using Configs;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.UnitPack.Systems
{
    public class UnitAnimationSystem : ISystem
    {
        public World World { get; set; }

        private Filter _animationFilter;

        private Singletone<GridComponent> _grid;    
        
        private Stash<TransformComponent> _transformStash;
        private Stash<UnitAnimationComponent> _unitAnimationStash;
        private Stash<MoveAnimationDataComponent> _animationDataStash;  
        private Stash<UnitComponent> _unitStash;

        private Event<UnitMovedEvent> _unitMovedEvent;

        private readonly WorldSettingsSo _worldSettings;

        public UnitAnimationSystem(WorldSettingsSo worldSettings)
        {
            _worldSettings = worldSettings;
        }

        public void OnAwake()
        {
            _animationFilter = World.Filter.With<UnitAnimationComponent>().Build();
            
            _grid = new Singletone<GridComponent>(World);
            
            _transformStash = World.GetStash<TransformComponent>();
            _unitAnimationStash = World.GetStash<UnitAnimationComponent>();
            _animationDataStash = World.GetStash<MoveAnimationDataComponent>();
            _unitStash = World.GetStash<UnitComponent>();
            
            _unitMovedEvent = World.GetEvent<UnitMovedEvent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _animationFilter)
            {
                ref var animationComp = ref _unitAnimationStash.Get(entity);
                var tr = _transformStash.Get(entity).value;

                if (tr == null)
                {
                    animationComp.sequence.Stop();
                    _unitAnimationStash.Remove(entity);
                    continue;
                }

                if (animationComp.sequence.isAlive)
                    continue;

                if (animationComp.isStepPlaying)
                {
                    animationComp.isStepPlaying = false;
                    animationComp.index++;
                    _unitMovedEvent.NextFrame(new UnitMovedEvent());

                    if (animationComp.index >= animationComp.points.Count)
                    {
                        _unitAnimationStash.Remove(entity);
                        continue;
                    }

                    if (!animationComp.isSlide)
                    {
                        animationComp.stepWait = _worldSettings.unitStepLandingPause;
                        continue;
                    }
                }

                if (animationComp.stepWait > 0f)
                {
                    animationComp.stepWait -= deltaTime;
                    continue;
                }

                var animationData = _animationDataStash.Get(_grid.Entity).animationData;

                var from = _grid.Comp.ToWorldCoord(animationComp.points[animationComp.index - 1]);
                var to = _grid.Comp.ToWorldCoord(animationComp.points[animationComp.index]);

                var baseY = _unitStash.Get(entity).posY;
                from.y = baseY;
                to.y = baseY;

                animationComp.sequence = animationComp.isSlide
                    ? BuildSlideStep(tr, to, animationData)
                    : BuildHopStep(tr, from, to, baseY, animationData);
                animationComp.isStepPlaying = true;
            }
        }

        // "Шахматный" прыжок по высокой дуге, разворот - во время взлёта
        public static Sequence BuildHopStep(Transform tr, Vector3 from, Vector3 to, float baseY, AnimationData data)
        {
            var sequence = Sequence.Create();

            var dir = to - tr.position;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.000001f)
            {
                var look = Quaternion.LookRotation(dir);
                var angle = Quaternion.Angle(tr.rotation, look);

                if (angle > 0.1f && data.rotateSpeed > 0f)
                    sequence.Group(Tween.Rotation(tr, tr.rotation, look,
                        Mathf.Min(angle / data.rotateSpeed, data.moveDuration * 0.5f), data.rotateEase));
            }

            var arcHeight = data.arcHeight;

            return sequence.Group(Tween.Custom(0f, 1f, data.moveDuration, t =>
            {
                if (tr == null)
                    return;

                var pos = Vector3.LerpUnclamped(from, to, t);
                pos.y = baseY + arcHeight * 4f * t * (1f - t);
                tr.position = pos;
            }, data.moveEase));
        }

        private static Sequence BuildSlideStep(Transform tr, Vector3 to, AnimationData data)
        {
            var from = new Vector3(tr.position.x, to.y, tr.position.z);
            return Sequence.Create(Tween.Position(tr, from, to, data.moveDuration, data.slideEase));
        }
        
        public void Dispose()
        {
            foreach (var entity in _animationFilter)
            {
                ref var animationComp = ref _unitAnimationStash.Get(entity);
                animationComp.sequence.Stop();
            }
        }
    }
}
