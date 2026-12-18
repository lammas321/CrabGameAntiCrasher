using CrabDevKit.Intermediary;
using HarmonyLib;
using System;

namespace AntiCrasher.Validation;

internal static class CosmeticsValidation
{
    private const int MaxSerializedLength = 16 * 1024;
    private const int MaxDropAttributes = 8;
    private const int MaxDropAttributeKeyLength = 64;
    private const int MaxDropAttributeValueLength = 256;

    private static readonly RateLimiter<ulong> _inventoryLimiter = new(TimeSpan.FromSeconds(1.0), 3);
    private static readonly RateLimiter<ulong> _receivedDropLimiter = new(TimeSpan.FromSeconds(1.0), 3);


    internal static bool IsSerializedLengthValid(Packet packet)
    {
        int initialReadPos = packet.get_readPos();
        int length = packet.ReadInt(true);
        packet.set_readPos(initialReadPos);
        return length >= 0 && length <= MaxSerializedLength;
    }

    private static bool TrySkipString(Packet packet, int maxLength)
    {
        if (packet.UnreadLength() < sizeof(int))
            return false;

        int length = packet.ReadInt(true);
        if (length < 0 || length > maxLength || length > packet.UnreadLength())
            return false;

        packet.set_readPos(packet.get_readPos() + length);
        return true;
    }

    private static bool AreDropAttributesValid(Packet packet)
    {
        if (packet.UnreadLength() < sizeof(int) * 2)
            return false;

        packet.ReadInt(true); // steamItemDef, discard
        int count = packet.ReadInt(true);
        if (count < 0 || count > MaxDropAttributes)
            return false;

        for (int i = 0; i < count; i++)
            if (!TrySkipString(packet, MaxDropAttributeKeyLength) || !TrySkipString(packet, MaxDropAttributeValueLength))
                return false;

        return true;
    }

    // Don't store or relay huge or negative cosmetics, which the host resends with every spawn, or bursts of them, which every other client queues and loads one at a time
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerInventorySerialized))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerInventorySerialized(ulong param_0, Packet param_1)
        => IsSerializedLengthValid(param_1) && _inventoryLimiter.TryUse(param_0);

    // Don't relay drop alerts with too many or too long attributes, or in long bursts, which clients queue for the win screen
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerReceivedDrop))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerReceivedDrop(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();
        bool valid = AreDropAttributesValid(param_1);
        param_1.set_readPos(initialReadPos);
        return valid && _receivedDropLimiter.TryUse(param_0);
    }
}