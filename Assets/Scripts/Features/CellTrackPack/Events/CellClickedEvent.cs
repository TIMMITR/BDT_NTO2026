using Features.GridPack.Data;
using Scellecs.Morpeh;

namespace Features.CellTrackPack.Events
{
    public struct CellClickedEvent : IEventData
    {
        public CellCoord cellCoord;

        public CellClickedEvent(CellCoord cellCoord)
        {
            this.cellCoord = cellCoord;
        }
    }
}
