using System;
using System.Collections.Generic;
using Configs;
using Features.BuffPack.Requests;
using Features.InputPack.Requests;
using Features.ItemsPack.Cards.Data;
using Features.ItemsPack.Cards.Events;
using Features.ItemsPack.Cards.Requests;
using Features.ItemsPack.Cards.Views;
using Features.ManaPack;
using Features.RaycastPack;
using Features.StatePack.Components;
using Features.StatePack.Events;
using Features.TutorialPack.Components;
using Features.UnitPack.Components;
using Global;
using Scellecs.Morpeh;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Features.ItemsPack.Cards
{
    public sealed class CardsSystem : ISystem
    {
        public World World { get; set; }

        private Filter _raycastFilter;
        private Filter _unitFilter;
        
        private Stash<RaycastComponent> _raycastStash;
        private Stash<UnitComponent> _unitStash;

        private Singletone<TurnPhaseComponent> _turnPhase;
        private Singletone<TutorialComponent> _tutorial;
        
        private Event<LmbStartEvent> _lmbStartEvent;
        private Event<ShowCardsEvent> _showCardsEvent;
        private Event<CardUsedEvent> _cardUsedEvent;
        private Event<PhaseChangedEvent> _phaseChangedEvent;
        
        private Request<CardPickRequest> _cardPickRequest;
        private Request<ManaChangeRequest> _manaChangeRequest;
        private Request<ApplyBuffRequest> _applyBuffRequest;
        
        private readonly CardsConfigSo _cardsConfig;
        
        private bool _cardUsedThisTurn;
        
        public CardsSystem(CardsConfigSo cardsConfig)
        {
            _cardsConfig = cardsConfig;
        }

        public void OnAwake()
        {
            _raycastFilter = World.Filter.With<RaycastComponent>().Build();
            _unitFilter = World.Filter.With<UnitComponent>().Build();
            
            _raycastStash = World.GetStash<RaycastComponent>();
            _unitStash = World.GetStash<UnitComponent>();

            _turnPhase = new Singletone<TurnPhaseComponent>(World);
            _tutorial = new Singletone<TutorialComponent>(World);
            
            _lmbStartEvent = World.GetEvent<LmbStartEvent>();
            _showCardsEvent  = World.GetEvent<ShowCardsEvent>();
            _cardUsedEvent = World.GetEvent<CardUsedEvent>();
            _phaseChangedEvent = World.GetEvent<PhaseChangedEvent>();
            
            _cardPickRequest = World.GetRequest<CardPickRequest>();
            _manaChangeRequest = World.GetRequest<ManaChangeRequest>();
            _applyBuffRequest = World.GetRequest<ApplyBuffRequest>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var evt in _phaseChangedEvent.publishedChanges)
                if (evt.phase == TurnPhase.Player && evt.type == TurnType.Start)
                    _cardUsedThisTurn = false;
            
            foreach (var _ in _lmbStartEvent.publishedChanges)
            {
                if (_turnPhase.Comp.phase != TurnPhase.Player) 
                    continue;
                if (_tutorial.Exists && !_tutorial.Comp.allowItems)
                    continue;
                if (_raycastFilter.IsEmpty())
                    continue;
                ref var raycastComponent = ref _raycastStash.Get(_raycastFilter.First());
                if (!raycastComponent.hasHit) 
                    continue;

                if (!raycastComponent.hitCollider.gameObject.GetComponent<CardItemView>()) 
                    continue;
                if (_cardUsedThisTurn)
                {
                    // todo сделать какой-то сигнал
                    Debug.Log("Карты уже использованы в этот ход");
                    continue;
                }
                
                _cardUsedThisTurn = true;
                
                var availableCards = new List<CardsSo>(_cardsConfig.cards);
                var data = new List<CardsHolderData>();
                for (var i = 0; i < 3 && availableCards.Count > 0; i++)
                {
                    var randomIndex = Random.Range(0, availableCards.Count);
                    data.Add(availableCards[randomIndex].cardsHolderData);
                    availableCards.RemoveAt(randomIndex);
                }
                _showCardsEvent.NextFrame(new ShowCardsEvent
                {
                    cardsHolderDatas = data
                });
            }

            foreach (var cardPick in _cardPickRequest.Consume())
            {
                if (_turnPhase.Comp.phase != TurnPhase.Player) 
                    continue;
                if (_tutorial.Exists && !_tutorial.Comp.allowItems)
                    continue;

                _cardUsedEvent.NextFrame(new CardUsedEvent { cardType = cardPick.cardType });

                BuffStatType buffStatType = BuffStatType.None;
                TeamSide teamSide = TeamSide.None;
                int amount = 0;
                int duration = 0;

                switch (cardPick.cardType)
                {
                    case CardType.TheFool: // 
                        buffStatType = BuffStatType.MaxSpeed;
                        teamSide = TeamSide.Player;
                        amount = -1;
                        duration = 1;
                        break;
                    case CardType.TheMagician: // +3 маны
                        _manaChangeRequest.Publish(new ManaChangeRequest(2));
                        break;
                    case CardType.TheEmperor: // +1 урон
                        buffStatType = BuffStatType.Damage;
                        amount = 1;
                        teamSide = TeamSide.Player;
                        duration = 1;
                        break;
                    case CardType.WheelOfFortune: // 
                        buffStatType = BuffStatType.Health;
                        teamSide = TeamSide.Player;
                        amount = 2;
                        duration = 1;
                        break;
                    case CardType.TheMoon: // 
                        buffStatType = BuffStatType.MaxHealth;
                        teamSide = TeamSide.Player;
                        amount = -2;
                        duration = 3;
                        break;
                    case CardType.TheWorld: // 
                        buffStatType = BuffStatType.Damage;
                        teamSide = TeamSide.Enemy;
                        amount = 1;
                        duration = 2;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                if (buffStatType == BuffStatType.None)
                    return;

                foreach (var unit in _unitFilter)
                {
                    if (_unitStash.Get(unit).teamSide == teamSide)
                        _applyBuffRequest.Publish(new ApplyBuffRequest(unit, buffStatType, amount, duration));
                }
            }
        }
        
        public void Dispose() { }
    }
}