using Scellecs.Morpeh;

namespace Features.UnitPack.Events
{
    public struct UnitClickedEvent : IEventData
    {
        public Entity unit;
    }
}
