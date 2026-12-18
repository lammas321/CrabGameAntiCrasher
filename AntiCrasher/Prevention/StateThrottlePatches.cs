using HarmonyLib;
using System;

namespace AntiCrasher.Prevention;

internal static class StateThrottlePatches
{
    private static readonly LatestPacketThrottle _positionThrottle = new(TimeSpan.FromSeconds(1.0 / 10.0), ServerHandle.PlayerPosition);
    private static readonly LatestPacketThrottle _rotationThrottle = new(TimeSpan.FromSeconds(1.0 / 5.0), ServerHandle.PlayerRotation);
    private static readonly LatestPacketThrottle _animationThrottle = new(TimeSpan.FromSeconds(1.0 / 4.0), ServerHandle.PlayerAnimation);
    private static readonly LatestPacketThrottle _activeItemThrottle = new(TimeSpan.FromSeconds(1.0 / 5.0), ServerHandle.PlayerActiveItem);
    private static readonly LatestPacketThrottle _spectatingThrottle = new(TimeSpan.FromSeconds(1.0 / 5.0), ServerHandle.SpectatingWho);


    // Don't act on or relay what players report about themselves more often than vanilla clients report it, holding back the latest until the rate allows so it's never lost
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerPosition))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Throttling)]
    internal static bool PreServerHandlePlayerPosition(ulong param_0, Packet param_1, bool __runOriginal)
        => __runOriginal && _positionThrottle.TryHandleNow(param_0, param_1);

    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerRotation))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Throttling)]
    internal static bool PreServerHandlePlayerRotation(ulong param_0, Packet param_1, bool __runOriginal)
        => __runOriginal && _rotationThrottle.TryHandleNow(param_0, param_1);

    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerAnimation))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Throttling)]
    internal static bool PreServerHandlePlayerAnimation(ulong param_0, Packet param_1, bool __runOriginal)
        => __runOriginal && _animationThrottle.TryHandleNow(param_0, param_1);

    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerActiveItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Throttling)]
    internal static bool PreServerHandlePlayerActiveItem(ulong param_0, Packet param_1, bool __runOriginal)
        => __runOriginal && _activeItemThrottle.TryHandleNow(param_0, param_1);

    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.SpectatingWho))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Throttling)]
    internal static bool PreServerHandleSpectatingWho(ulong param_0, Packet param_1, bool __runOriginal)
        => __runOriginal && _spectatingThrottle.TryHandleNow(param_0, param_1);


    // Show everyone what a player holds before showing them using it, since clients ignore uses of anything but what they're shown holding
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.UseItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Throttling)]
    internal static void PreServerHandleUseItem(ulong param_0)
    {
        _activeItemThrottle.HandleWaitingNow(param_0);
    }


    [HarmonyPatch(typeof(SteamPacketManager), nameof(SteamPacketManager.Update))]
    [HarmonyPostfix]
    internal static void PostSteamPacketManagerUpdate()
    {
        _positionThrottle.HandleWaiting();
        _rotationThrottle.HandleWaiting();
        _animationThrottle.HandleWaiting();
        _activeItemThrottle.HandleWaiting();
        _spectatingThrottle.HandleWaiting();
    }
}