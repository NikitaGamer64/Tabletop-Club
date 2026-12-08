using System;
using System.Collections.Generic;
using TabletopHub.Shared.Models;
using UnityEngine;

namespace TabletopHub.Core.Lobby
{
    public sealed class LocalLobbyService : ILobbyService
    {
        private const float FakeLatency = 0.1f;

        private readonly Dictionary<RoomId, RoomState> _rooms = new();
        private RoomId _currentRoom;

        public event Action<LobbySnapshot> LobbyChanged;
        public event Action<RoomState> RoomChanged;
        public event Action<RoomId, string> KickedFromRoom;

        public LocalLobbyService()
        {
            AddRoom(new GameId("checkers"), 2, isPrivate: false, owner: "Бот Фёдор");
            AddRoom(new GameId("checkers"), 4, isPrivate: false, owner: "Бот Мария");
            AddRoom(new GameId("chess"), 2, isPrivate: true, owner: "Бот Пётр");
        }

        public void CreateRoom(RoomSettings settings, Action<RoomState> onJoined, Action<string> onError)
        {
            Delay(() =>
            {
                var room = AddRoom(settings.Game, settings.MaxPlayers,
                    settings.IsPrivate, owner: "Вы");
                _currentRoom = room.Id;
                onJoined?.Invoke(room);
            });
        }

        public void JoinRoom(RoomId id, string code, Action<RoomState> onJoined, Action<string> onError)
        {
            Delay(() =>
            {
                if (!_rooms.TryGetValue(id, out var room))
                {
                    onError?.Invoke("Комната не найдена");
                    return;
                }
                _currentRoom = id;
                onJoined?.Invoke(room);
            });
        }

        public void LeaveRoom() => _currentRoom = default;

        public void SetReady(bool ready)
        {

        }

        private void Delay(Action action) =>
            DelayRunner.Run(FakeLatency, action);

        private RoomState AddRoom(GameId game, int maxPlayers, bool isPrivate, string owner)
        {
            var id = new RoomId(Guid.NewGuid().ToString("N")[..8]);
            var room = new RoomState(id,
                new RoomSettings(game, maxPlayers, isPrivate),
                new[] { new PlayerInfo("local", owner, PlayerState.Ready, isOwner: true) });
            _rooms.Add(id, room);
            LobbyChanged?.Invoke(new LobbySnapshot(RoomList()));
            return room;
        }

        private RoomState[] RoomList()
        {
            var arr = new RoomState[_rooms.Count];
            _rooms.Values.CopyTo(arr, 0);
            return arr;
        }
    }
}
