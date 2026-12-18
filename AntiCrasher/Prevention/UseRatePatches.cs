using CrabDevKit.Intermediary;
using HarmonyLib;
using System;
using System.Collections.Generic;

namespace AntiCrasher.Prevention;

internal static class UseRatePatches
{
    private const int UseBurst = 3;
    private const double SecondsPerMinute = 60.0;
    private static readonly TimeSpan FreshItemUseDelay = TimeSpan.FromSeconds(0.5);


    private static readonly Dictionary<int, RateLimiter<ulong>> _useLimiters = [];


    private static TimeSpan GetUseInterval(float rpm)
    {
        if (rpm <= 0f)
            return FreshItemUseDelay;

        TimeSpan interval = TimeSpan.FromSeconds(SecondsPerMinute / rpm);
        return interval < FreshItemUseDelay ? interval : FreshItemUseDelay;
    }

    private static RateLimiter<ulong> GetUseLimiter(int itemId)
    {
        if (!_useLimiters.TryGetValue(itemId, out RateLimiter<ulong> limiter))
        {
            limiter = new(GetUseInterval(ItemManager.GetItemById(itemId).gunComponent.rpm), UseBurst);
            _useLimiters[itemId] = limiter;
        }

        return limiter;
    }


    // Don't relay uses of a vanilla gun or melee weapon faster than vanilla clients can use it, each of which every other client draws, beyond the bursts lag bunches them into
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.UseItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleUseItem(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();
        int itemId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (!VanillaContent.IsItemOf(itemId, VanillaContent.ReusableItemClasses))
            return true;

        return GetUseLimiter(itemId).TryUse(param_0);
    }
}