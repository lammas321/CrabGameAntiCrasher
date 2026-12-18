using CrabDevKit.Intermediary;
using HarmonyLib;
using System;

namespace AntiCrasher.Prevention;

internal static class InteractLimitPatches
{
    private static readonly RateLimiter<(ulong ClientId, int SharedId)> _snowballPileLimiter = new(TimeSpan.FromSeconds(0.5), 3);
    private static readonly RateLimiter<(ulong ClientId, int SharedId)> _lobbyReadyLimiter = new(TimeSpan.FromSeconds(1.0), 3);


    // Don't broadcast interactions with snowball piles or the lobby ready button faster than vanilla clients' cooldown on each, beyond the bursts lag bunches them into
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.TryInteract))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleTryInteract(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();
        int sharedId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (!SharedObjectManager.Instance.Contains(sharedId))
            return true;

        SharedObject shared = SharedObjectManager.Instance.GetSharedObject(sharedId);
        if (VanillaContent.IsExactly<Deobf_SnowballPile>(shared))
            return _snowballPileLimiter.TryUse((param_0, sharedId));

        if (VanillaContent.IsExactly<LobbyReadyInteract>(shared))
            return _lobbyReadyLimiter.TryUse((param_0, sharedId));

        return true;
    }
}