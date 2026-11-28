using System.Collections.Generic;
using Configs;
using Features.BattlePack;
using Features.SpellPack.Components;
using Features.StatePack.Components;
using Features.StatePack.Events;
using Scellecs.Morpeh;

namespace Features.SpellPack.Systems
{
    public sealed class SpellUsageSystem : ISystem
    {
        public World World { get; set; }

        private Filter _usedFilter;
        
        private Stash<UsedSpellsComponent> _usedStash;
        
        private Event<BattleEvent> _battleEvent;
        private Event<PhaseChangedEvent> _phaseChangedEvent;

        public void OnAwake()
        {
            _usedFilter = World.Filter.With<UsedSpellsComponent>().Build();
            
            _usedStash = World.GetStash<UsedSpellsComponent>();
            
            _battleEvent = World.GetEvent<BattleEvent>();
            _phaseChangedEvent = World.GetEvent<PhaseChangedEvent>();

            if (_usedFilter.IsEmpty())
                _usedStash.Set(World.CreateEntity(), new UsedSpellsComponent(new HashSet<SpellConfigSo>()));
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var _ in _battleEvent.publishedChanges)
                _usedStash.Get(_usedFilter.First()).usedSpells.Clear();
 
            foreach (var evt in _phaseChangedEvent.publishedChanges)
            {
                if (evt.phase != TurnPhase.Player || evt.type != TurnType.Start)
                    continue;
 
                _usedStash.Get(_usedFilter.First()).usedSpells.Clear();
            }
        }

        public void Dispose() { }
    }
}