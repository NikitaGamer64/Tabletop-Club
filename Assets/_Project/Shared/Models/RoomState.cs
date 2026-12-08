namespace TabletopHub.Shared.Models
{
    public readonly struct RoomSettings
    {
        public readonly GameId Game;
        public readonly int MaxPlayers;
        public readonly bool IsPrivate;

        public RoomSettings(GameId game, int maxPlayers, bool isPrivate)
        {
            Game = game;
            MaxPlayers = maxPlayers;
            IsPrivate = isPrivate;
        }
    }

    public readonly struct RoomState
    {
        public readonly RoomId Id;
        public readonly RoomSettings Settings;
        public readonly PlayerInfo[] Players;

        public RoomState(RoomId id, RoomSettings settings, PlayerInfo[] players)
        {
            Id = id;
            Settings = settings;
            Players = players;
        }
    }

    public readonly struct LobbySnapshot
    {
        public readonly RoomState[] Rooms;
        public LobbySnapshot(RoomState[] rooms) => Rooms = rooms;
    }
}