using Features.ItemsPack.Cards.Data;
using Scellecs.Morpeh;

namespace Features.ItemsPack.Cards.Events
{
    public struct CardUsedEvent : IEventData
    {
        public CardType cardType;
    }
}
