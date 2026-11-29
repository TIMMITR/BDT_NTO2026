using Scellecs.Morpeh;

namespace Features.TutorialPack.Components
{
    public struct TutorialComponent : IComponent
    {
        public bool allowMove;
        public bool allowAttack;
        public bool allowSpellSelect;
        public bool allowEndTurn;
        public bool allowItems;
    }
}
