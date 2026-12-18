namespace AntiCrasher;

internal static class PatchPriority
{
    public const int Tracking = int.MaxValue;

    public const int Validation = int.MaxValue;
    public const int Prevention = int.MaxValue - 1;
    public const int Throttling = int.MaxValue - 2;

    public const int PacketGate = int.MinValue;
    public const int DataFix = int.MinValue;
}