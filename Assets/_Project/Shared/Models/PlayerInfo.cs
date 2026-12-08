namespace TabletopHub.Shared.Models
{
    public enum PlayerState { Joining, Ready, Playing, Disconnected }

public readonly struct PlayerInfo
{
    public readonly string UserId;
    public readonly string DisplayName;
    public readonly PlayerState State;
    public readonly bool IsOwner;

    public PlayerInfo(string userId, string displayName,
        PlayerState state = PlayerState.Joining, bool isOwner = false)
    {
        UserId = userId;
        DisplayName = displayName;
        State = state;
        IsOwner = isOwner;
    }
}
}
