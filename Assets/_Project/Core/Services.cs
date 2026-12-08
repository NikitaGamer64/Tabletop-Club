namespace TabletopHub.Core
{
    public static class Services
    {
        public static Lobby.ILobbyService Lobby { get; } = new Lobby.LocalLobbyService();
    }
}
