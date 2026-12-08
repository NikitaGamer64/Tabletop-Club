using UnityEngine;
using TabletopHub.Shared.Models;

public class LobbySmokeTest : MonoBehaviour
{
    private void Start()
    {
        var lobby = TabletopHub.Core.Services.Lobby;
        lobby.LobbyChanged += snap =>
        {
            foreach (var r in snap.Rooms)
                Debug.Log($"Комната {r.Id}: игра {r.Settings.Game}, игроков до {r.Settings.MaxPlayers}, владелец {r.Players[0].DisplayName}");
        };
        lobby.CreateRoom(new RoomSettings(new GameId("checkers"), 2, false),
            room => Debug.Log($"Зашли в созданную комнату {room.Id}"),
            err => Debug.LogError(err));
    }
}