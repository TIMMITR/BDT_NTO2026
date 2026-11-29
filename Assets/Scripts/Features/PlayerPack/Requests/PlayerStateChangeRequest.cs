using Scellecs.Morpeh;

namespace Features.PlayerPack.Requests
{
    public struct PlayerStateChangeRequest : IRequestData
    {
        public bool? positionState; // null - переключить текущее
    }
}
