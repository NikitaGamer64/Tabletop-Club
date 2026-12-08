namespace TabletopHub.Shared.Models
{
    public readonly struct GameId
    {
        public readonly string Value;
        public GameId(string value) => Value = value;
        public override string ToString() => Value ?? "";
    }

    public readonly struct RoomId
    {
        public readonly string Value;
        public RoomId(string value) => Value = value;
        public override string ToString() => Value ?? "";
    }
}