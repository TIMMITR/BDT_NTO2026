using Configs;
using Features.CellSelectionPack.Requests;
using Features.ControlPointPack.Components;
using Features.ManaPack;
using Features.StatePack.Requests;
using Features.StoryTalkPack.Data;
using Features.StoryTalkPack.Events;
using Features.StoryTalkPack.Requests;
using Features.UnitPack.Components;
using Global;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.BattlePack.Systems
{
    public class BattleRestartSystem : ISystem
    {
        public World World { get; set; }

        private readonly int _battleCount;

        public BattleRestartSystem(int battleCount)
        {
            _battleCount = battleCount;
        }

        private Filter _unitFilter;
        private Filter _controlPointFilter;
        private Filter _baseFilter;

        private Singletone<ManaComponent> _mana;
        private Singletone<BattleComponent> _battle;

        private Stash<DeadTag> _deadStash;
        private Stash<DestroyTag> _destroyStash;
        private Stash<UnitComponent> _unitStash;
        private Stash<BaseTag> _baseTagStash;
        private Stash<ControlPointComponent> _controlPointStash;

        private Request<BattleRequest> _battleRequest;
        private Request<StartPlayerTurnRequest> _startPlayerTurnRequest;
        private Request<DeselectUnitRequest> _deselectRequest;
        private Request<ClearColorsRequest> _clearColorsRequest;
        private Request<StoryTalkShowRequest> _storyTalkShowRequest;
        private Request<ManaChangeRequest> _manaRequest;

        private Event<StoryTalkFinishEvent> _storyTalkFinishEvent;
        private Event<BattleEvent> _battleEvent;

        private bool _isRestarting;
        private bool _transitionPending;
        private bool _isDefeat;
        private StoryTalk _transitionTalk;

        public void OnAwake()
        {
            _unitFilter = World.Filter.With<UnitComponent>().Build();
            _controlPointFilter = World.Filter.With<ControlPointComponent>().Build();

            _baseFilter = World.Filter
                .With<BaseTag>()
                .With<DeadTag>()
                .Build();

            _mana = new Singletone<ManaComponent>(World);
            _battle = new Singletone<BattleComponent>(World);

            _deadStash = World.GetStash<DeadTag>();
            _destroyStash = World.GetStash<DestroyTag>();
            _unitStash = World.GetStash<UnitComponent>();
            _baseTagStash = World.GetStash<BaseTag>();
            _controlPointStash = World.GetStash<ControlPointComponent>();

            _battleRequest = World.GetRequest<BattleRequest>();
            _startPlayerTurnRequest = World.GetRequest<StartPlayerTurnRequest>();
            _deselectRequest = World.GetRequest<DeselectUnitRequest>();
            _clearColorsRequest = World.GetRequest<ClearColorsRequest>();
            _storyTalkShowRequest = World.GetRequest<StoryTalkShowRequest>();
            _manaRequest = World.GetRequest<ManaChangeRequest>();

            _storyTalkFinishEvent = World.GetEvent<StoryTalkFinishEvent>();
            _battleEvent = World.GetEvent<BattleEvent>();

            _isRestarting = true;
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _battleEvent.publishedChanges)
                _isRestarting = false;

            if (!_isRestarting)
            {
                if (!_baseFilter.IsEmpty())
                    BeginTransition(false);
                else if (!HasAlivePlayerUnits())
                    BeginTransition(true);
                else if (!HasAliveEnemyUnits() && AllPointsCaptured())
                    BeginTransition(false);
            }

            if (!_transitionPending || !_controlPointFilter.IsEmpty() || !_unitFilter.IsEmpty())
                return;

            if (_transitionTalk == null)
            {
                EndTransition();
                return;
            }

            foreach (var evt in _storyTalkFinishEvent.publishedChanges)
            {
                if (evt.talk != _transitionTalk)
                    continue;

                EndTransition();
                break;
            }
        }

        private void BeginTransition(bool isDefeat)
        {
            foreach (var unit in _unitFilter)
            {
                if (!_deadStash.Has(unit))
                    _deadStash.Add(unit);
                if (!_destroyStash.Has(unit))
                    _destroyStash.Add(unit);
            }

            foreach (var cp in _controlPointFilter)
            {
                if (!_deadStash.Has(cp))
                    _deadStash.Add(cp);
                if (!_destroyStash.Has(cp))
                    _destroyStash.Add(cp);
            }

            _transitionTalk = isDefeat ? _battle.Comp.defeatStoryTalk : _battle.Comp.endStoryTalk;

            _isRestarting = true;
            _transitionPending = true;
            _isDefeat = isDefeat;

            if (_transitionTalk != null)
                _storyTalkShowRequest.Publish(new StoryTalkShowRequest(_transitionTalk), allowNextFrame: true);
        }

        private void EndTransition()
        {
            var nextId = _isDefeat ? _battle.Comp.currentBattleId : _battle.Comp.currentBattleId + 1;

            if (nextId >= _battleCount)
            {
                Application.Quit();
                return;
            }

            _deselectRequest.Publish(new DeselectUnitRequest(), allowNextFrame: true);
            _clearColorsRequest.Publish(new ClearColorsRequest(), allowNextFrame: true);
            _startPlayerTurnRequest.Publish(new StartPlayerTurnRequest(), allowNextFrame: true);

            _manaRequest.Publish(new ManaChangeRequest(-_mana.Comp.currentMana), allowNextFrame: true);

            _battleRequest.Publish(new BattleRequest { id = nextId }, allowNextFrame: true);

            _transitionPending = false;
            _transitionTalk = null;
            _isDefeat = false;
        }

        private bool HasAlivePlayerUnits()
        {
            foreach (var unit in _unitFilter)
            {
                if (_deadStash.Has(unit) || _destroyStash.Has(unit))
                    continue;

                if (_unitStash.Get(unit).teamSide == TeamSide.Player)
                    return true;
            }
            return false;
        }

        private bool HasAliveEnemyUnits()
        {
            foreach (var unit in _unitFilter)
            {
                if (_deadStash.Has(unit) || _destroyStash.Has(unit) || _baseTagStash.Has(unit))
                    continue;

                if (_unitStash.Get(unit).teamSide == TeamSide.Enemy)
                    return true;
            }
            return false;
        }

        private bool AllPointsCaptured()
        {
            foreach (var controlPoint in _controlPointFilter)
                if (_controlPointStash.Get(controlPoint).teamSide != TeamSide.Player)
                    return false;

            return true;
        }

        public void Dispose() {}
    }
}