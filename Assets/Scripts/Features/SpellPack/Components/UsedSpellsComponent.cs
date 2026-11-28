using System.Collections.Generic;
using Configs;
using Scellecs.Morpeh;

namespace Features.SpellPack.Components
{
    public struct UsedSpellsComponent : IComponent
    {
        public HashSet<SpellConfigSo> usedSpells;

        public UsedSpellsComponent(HashSet<SpellConfigSo> usedSpells)
        {
            this.usedSpells = usedSpells;
        }
    }
}