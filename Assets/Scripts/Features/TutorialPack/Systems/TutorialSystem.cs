using System;
using System.Collections.Generic;
using Configs;
using Features.CellSelectionPack.Components;
using Features.CellSelectionPack.Requests;
using Features.CellSelectionPack.Tags;
using Features.CellTrackPack.Events;
using Features.GridPack.Components;
using Features.GridPack.Data;
using Features.FightPack.Components;
using Features.HealthPack;
using Features.ItemsPack.Cards.Events;
using Features.PlayerPack.Events;
using Features.SpellPack.Components;
using Features.StatePack.Components;
using Features.StatePack.Events;
using Features.StoryTalkPack.Data;
using Features.StoryTalkPack.Events;
using Features.StoryTalkPack.Requests;
using Features.TutorialPack.Components;
using Features.TypingPack.Components;
using Features.TypingPack.Requests;
using Features.UnitPack.Components;
using Features.UnitPack.Events;
using Global;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.TutorialPack.Systems
{
    public enum TutorialSignal
    {
        None,
        UnitMoved,
        SpellSelected,
        CellHovered,
        SpellUsed,
        EnemyHit,
        PlayerTurnEnded,
        BaseDestroyed,
        PlayerUnitClicked,
        EnemyUnitClicked,
        PathDrawn,
        RangeShown,
        SpellIndexSelected,
        TargetCellClicked,
        UnitReachedCell,
        CameraButtonClicked,
        CardUsed
    }

    [Serializable]
    public class TutorialStep
    {
        public StoryTalk talk;
        public TutorialSignal stopSignal = TutorialSignal.None;
        public int spellIndex;
        public int cellQ;
        public int cellR;
        public bool highlightTargetCell;
        public bool freezeTime = true;
    }
    
    public sealed class TutorialSystem : ISystem
    {
        public World World { get; set; }

        private readonly PlayerInputActions _inputActions;
        private readonly List<TutorialStep> _steps;

        private int _index = -1;
        private bool _isStarted;
        private bool _isFinished;
        private bool _isTalkPlaying;
        private bool _frozen;
        private float _savedTimeScale = 1f;
        private int _anotherTalkDepth;
        private int _skipFrames = 2;

        private bool _spellSelectedPrev;
        private bool _baseDeadPrev;

        private Filter _spellFilter;
        private Filter _attackFilter;
        private Filter _baseFilter;
        private Filter _typingFilter;
        private Filter _phaseFilter;
        private Filter _unitFilter;

        private Stash<UnitComponent> _unitStash;
        private Stash<TypingComponent> _typingStash;
        private Stash<TurnPhaseComponent> _phaseStash;
        private Stash<TutorialComponent> _tutorialStash;
        private Stash<SpellListComponent> _spellListStash;
        private Stash<PlannedPathComponent> _plannedPathStash;
        private Stash<PlannedRangeComponent> _plannedRangeStash;
        private Stash<CellPositionComponent> _positionStash;
        
        private Singletone<PlayerSelectionTag> _selection;

        private Entity _tutorialEntity;
        
        private Request<StoryTalkShowRequest> _talkShowRequest;
        private Request<TypingSkipRequest> _typingSkipRequest;
        private Request<ColorCellRequest> _colorCellRequest;
        
        private Event<UnitMovedEvent> _movedEvent;
        private Event<UnitClickedEvent> _unitClickedEvent;
        private Event<CellClickedEvent> _cellClickedEvent;
        private Event<CellChooseChangedEvent> _cellEvent;
        private Event<HealthChangedEvent> _healthEvent;
        private Event<PhaseChangedEvent> _phaseEvent;
        private Event<CameraButtonClickedEvent> _cameraButtonEvent;
        private Event<CardUsedEvent> _cardUsedEvent;
        private Event<StoryTalkStartEvent> _talkStartEvent;
        private Event<StoryTalkFinishEvent> _talkFinishEvent;

        public TutorialSystem(PlayerInputActions inputActions, List<TutorialStep> steps)
        {
            _inputActions = inputActions;
            _steps = steps;
        }

        public void OnAwake()
        {
            _movedEvent = World.GetEvent<UnitMovedEvent>();
            _unitClickedEvent = World.GetEvent<UnitClickedEvent>();
            _cellClickedEvent = World.GetEvent<CellClickedEvent>();
            _cellEvent = World.GetEvent<CellChooseChangedEvent>();
            _healthEvent = World.GetEvent<HealthChangedEvent>();
            _phaseEvent = World.GetEvent<PhaseChangedEvent>();
            _cameraButtonEvent = World.GetEvent<CameraButtonClickedEvent>();
            _cardUsedEvent = World.GetEvent<CardUsedEvent>();
            _talkStartEvent = World.GetEvent<StoryTalkStartEvent>();
            _talkFinishEvent = World.GetEvent<StoryTalkFinishEvent>();

            _talkShowRequest = World.GetRequest<StoryTalkShowRequest>();
            _typingSkipRequest = World.GetRequest<TypingSkipRequest>();
            _colorCellRequest = World.GetRequest<ColorCellRequest>();

            _spellFilter = World.Filter.With<SpellDataComponent>().With<UnitComponent>().Build();
            _attackFilter = World.Filter.With<AttackDesireComponent>().With<UnitComponent>().Build();
            _baseFilter = World.Filter.With<BaseTag>().With<DeadTag>().Build();
            _typingFilter = World.Filter.With<TypingComponent>().Build();
            _phaseFilter = World.Filter.With<TurnPhaseComponent>().Build();
            _unitFilter = World.Filter.With<UnitComponent>().Build();

            _unitStash = World.GetStash<UnitComponent>();
            _typingStash = World.GetStash<TypingComponent>();
            _phaseStash = World.GetStash<TurnPhaseComponent>();
            _tutorialStash = World.GetStash<TutorialComponent>();
            _spellListStash = World.GetStash<SpellListComponent>();
            _plannedPathStash = World.GetStash<PlannedPathComponent>();
            _plannedRangeStash = World.GetStash<PlannedRangeComponent>();
            _positionStash = World.GetStash<CellPositionComponent>();

            _selection = new Singletone<PlayerSelectionTag>(World);
        }

        public void OnUpdate(float deltaTime)
        {
            var isSpellSelected = PlayerSpellSelected();
            var isBaseDead = !_baseFilter.IsEmpty();

            var sawTalkFinish = false;
            
            foreach (var _ in _talkStartEvent.publishedChanges)
                _anotherTalkDepth++;
            
            foreach (var _ in _talkFinishEvent.publishedChanges)
            {
                _anotherTalkDepth--;
                sawTalkFinish = true;
            }

            if (_isFinished)
                return;

            if (_index >= 0 && _index < _steps.Count && _steps[_index].highlightTargetCell)
            {
                var step = _steps[_index];
                _colorCellRequest.Publish(
                    new ColorCellRequest(new CellCoord(step.cellQ, step.cellR), ColorType.Tutorial),
                    allowNextFrame: true);
            }

            if (!_isStarted)
            {
                if (_skipFrames > 0)
                {
                    _skipFrames--;  
                }
                else if (_anotherTalkDepth <= 0)  // todo возможно стоит кидать ошибку при <0
                { 
                    _isStarted = true;
                    NextStep();
                }
            }
            else if (_isTalkPlaying)
            {
                TickTalk(sawTalkFinish);
            }
            else if (SignalFired(_steps[_index], isSpellSelected, isBaseDead))
            {
                NextStep();
            }

            _spellSelectedPrev = isSpellSelected;
            _baseDeadPrev = isBaseDead;
        }

        private void NextStep()
        {
            while (true)
            {
                _index++;

                if (_index >= _steps.Count)
                {
                    Finish();
                    return;
                }

                var step = _steps[_index];

                ApplyTutorial(step);

                if (step.talk != null)
                {
                    StartTalk(step);
                    return;
                }
                
                if (step.stopSignal != TutorialSignal.None)
                    return;
            }
        }

        private void StartTalk(TutorialStep step)
        {
            _isTalkPlaying = true;
            _inputActions.Gameplay.Disable();

            if (step.freezeTime)
            {
                _savedTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                _frozen = true;
            }

            _talkShowRequest.Publish(new StoryTalkShowRequest(step.talk));
        }

        private void TickTalk(bool sawFinish)
        {
            if (_frozen)
            {
                var typing = _typingStash.Get(_typingFilter.First());
                if (typing.active && typing.isTyping)
                    _typingSkipRequest.Publish(new TypingSkipRequest());
            }

            if (!sawFinish)
                return;

            _isTalkPlaying = false;
            _inputActions.Gameplay.Enable();

            if (_frozen)
            {
                Time.timeScale = _savedTimeScale;
                _frozen = false;
            }

            if (_steps[_index].stopSignal == TutorialSignal.None)
                NextStep();
        }

        private void ApplyTutorial(TutorialStep step)
        {
            if (_tutorialEntity == default)
                _tutorialEntity = World.CreateEntity();

            var tutorial = new TutorialComponent();

            switch (step.stopSignal)
            {
                case TutorialSignal.UnitMoved:
                    tutorial.allowMove = true;
                    break;
                case TutorialSignal.SpellSelected:
                    tutorial.allowSpellSelect = true;
                    break;
                case TutorialSignal.SpellUsed:
                case TutorialSignal.EnemyHit:
                    tutorial.allowAttack = true;
                    tutorial.allowSpellSelect = true;
                    break;
                case TutorialSignal.PlayerTurnEnded:
                    tutorial.allowEndTurn = true;
                    break;
                case TutorialSignal.SpellIndexSelected:
                    tutorial.allowSpellSelect = true;
                    break;
                case TutorialSignal.UnitReachedCell:
                    tutorial.allowMove = true;
                    break;
                case TutorialSignal.CardUsed:
                    tutorial.allowItems = true;
                    break;
            }

            if (tutorial.allowMove && step.highlightTargetCell)
            {
                tutorial.limitMoveToCell = true;
                tutorial.moveCellQ = step.cellQ;
                tutorial.moveCellR = step.cellR;
            }

            if (tutorial.allowAttack && step.highlightTargetCell)
            {
                tutorial.limitAttackToCell = true;
                tutorial.attackCellQ = step.cellQ;
                tutorial.attackCellR = step.cellR;
            }

            _tutorialStash.Set(_tutorialEntity, tutorial);
        }

        private void Finish()
        {
            _isFinished = true;

            if (_tutorialEntity != default && _tutorialStash.Has(_tutorialEntity))
                _tutorialStash.Remove(_tutorialEntity);

            Debug.Log("Step finished");
        }

        private bool SignalFired(TutorialStep step, bool spellSelectedNow, bool baseDeadNow)
        {
            switch (step.stopSignal)
            {
                case TutorialSignal.UnitMoved:
                    foreach (var _ in _movedEvent.publishedChanges)
                        return true;
                    
                    return false;

                case TutorialSignal.CellHovered:
                    foreach (var _ in _cellEvent.publishedChanges)
                        return true;
                    
                    return false;

                case TutorialSignal.SpellSelected:
                    return spellSelectedNow && !_spellSelectedPrev;

                case TutorialSignal.SpellUsed:
                    foreach (var unit in _attackFilter)
                        if (_unitStash.Get(unit).teamSide == TeamSide.Player)
                            return true;
                    
                    return false;

                case TutorialSignal.EnemyHit:
                    foreach (var e in _healthEvent.publishedChanges)
                        if (e.delta < 0 && !World.IsDisposed(e.entity) && _unitStash.Has(e.entity) && _unitStash.Get(e.entity).teamSide == TeamSide.Enemy)
                            return true;
                    
                    return false;

                case TutorialSignal.PlayerTurnEnded:
                    foreach (var e in _phaseEvent.publishedChanges)
                        if (e.phase == TurnPhase.Player && e.type == TurnType.End)
                            return true;
                    
                    return false;

                case TutorialSignal.BaseDestroyed:
                    return baseDeadNow && !_baseDeadPrev;

                case TutorialSignal.PlayerUnitClicked:
                    foreach (var e in _unitClickedEvent.publishedChanges)
                        if (!World.IsDisposed(e.unit) && _unitStash.Has(e.unit) && _unitStash.Get(e.unit).teamSide == TeamSide.Player)
                            return true;

                    return false;

                case TutorialSignal.EnemyUnitClicked:
                    foreach (var e in _unitClickedEvent.publishedChanges)
                        if (!World.IsDisposed(e.unit) && _unitStash.Has(e.unit) && _unitStash.Get(e.unit).teamSide == TeamSide.Enemy)
                            return true;

                    return false;

                case TutorialSignal.PathDrawn:
                    return _plannedPathStash.Has(_selection.Entity)
                           && _plannedPathStash.Get(_selection.Entity).path.Count > 1;

                case TutorialSignal.RangeShown:
                    return _plannedRangeStash.Has(_selection.Entity);

                case TutorialSignal.SpellIndexSelected:
                    foreach (var unit in _spellFilter)
                        if (_unitStash.Get(unit).teamSide == TeamSide.Player
                            && _spellListStash.Has(unit)
                            && _spellListStash.Get(unit).currentIndex == step.spellIndex)
                            return true;

                    return false;

                case TutorialSignal.TargetCellClicked:
                    foreach (var e in _cellClickedEvent.publishedChanges)
                        if (e.cellCoord.Q == step.cellQ && e.cellCoord.R == step.cellR)
                            return true;

                    return false;

                case TutorialSignal.CameraButtonClicked:
                    foreach (var _ in _cameraButtonEvent.publishedChanges)
                        return true;

                    return false;

                case TutorialSignal.CardUsed:
                    foreach (var _ in _cardUsedEvent.publishedChanges)
                        return true;

                    return false;

                case TutorialSignal.UnitReachedCell:
                    foreach (var unit in _unitFilter)
                        if (_unitStash.Get(unit).teamSide == TeamSide.Player
                            && _positionStash.Has(unit)
                            && _positionStash.Get(unit).coord.Q == step.cellQ
                            && _positionStash.Get(unit).coord.R == step.cellR)
                            return true;

                    return false;

                default:
                    return false;
            }
        }

        private bool PlayerSpellSelected()
        {
            foreach (var unit in _spellFilter)
                if (_unitStash.Get(unit).teamSide == TeamSide.Player)
                    return true;
            
            return false;
        }

        private bool IsPlayerPhase()
        {
            if (_phaseFilter.IsEmpty()) 
                return false;
            
            return _phaseStash.Get(_phaseFilter.First()).phase == TurnPhase.Player;
        }

        public void Dispose()
        {
            if (_frozen) 
                Time.timeScale = _savedTimeScale;
            
            _inputActions.Gameplay.Enable();
        }
    }
}