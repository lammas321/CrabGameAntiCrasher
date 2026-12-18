using HarmonyLib;
using System;
using System.Collections.Generic;

namespace AntiCrasher.Prevention;

internal static class SpawnRequestPatches
{
    private static readonly RateLimiter<ulong> _spawnRequestLimiter = new(TimeSpan.FromSeconds(5.0), 2);
    private static readonly HashSet<ulong> _awaitingAllPlayers = [];


    // Don't spawn a client more often than vanilla clients ask, every 5 seconds until they've spawned, which resends their cosmetics to everyone each time, beyond the bursts lag bunches them into
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.GameRequestToSpawn))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleGameRequestToSpawn(ulong param_0)
    {
        if (!_spawnRequestLimiter.TryUse(param_0))
            return false;

        _awaitingAllPlayers.Add(param_0);
        return true;
    }

    // Don't send a client everyone's spawns and cosmetics more than once for each spawn request, right after which vanilla clients ask for them
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.GameRequestAllPlayers))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleGameRequestAllPlayers(ulong param_0)
        => _awaitingAllPlayers.Remove(param_0);
}