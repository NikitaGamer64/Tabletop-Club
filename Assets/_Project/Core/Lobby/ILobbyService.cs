using System;
using TabletopHub.Shared.Models;

namespace TabletopHub.Core.Lobby
{
    public interface ILobbyService
    {
        /// <summary>Полный список комнат и каждое его изменение.</summary>
        event Action<LobbySnapshot> LobbyChanged;

        /// <summary>Обновилась конкретная комната (состав игроков, статусы).</summary>
        event Action<RoomState> RoomChanged;

        /// <summary>Вас выкинули из комнаты: хост распустил, кик, сбой.</summary>
        event Action<RoomId, string> KickedFromRoom;

        void CreateRoom(RoomSettings settings, Action<RoomState> onJoined, Action<string> onError);
        void JoinRoom(RoomId id, string code, Action<RoomState> onJoined, Action<string> onError);
        void LeaveRoom();
        void SetReady(bool ready);
    }
}
