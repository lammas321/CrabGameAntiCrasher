using HarmonyLib;

namespace AntiCrasher.Prevention;

internal static class PlayerStatePatches
{
    // Don't relay what a player holds while the host has no player for them, which every vanilla client looks up without checking and throws on, losing the rest of that frame's packets
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerActiveItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandlePlayerActiveItem(ulong param_0)
        => GameManager.Instance && GameManager.Instance.activePlayers.ContainsKey(param_0);

    // Don't relay another death of a player the host already has dead, which every client's mode would act on again
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerDied))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandlePlayerDied(ulong param_0)
    {
        if (!GameManager.Instance || !GameManager.Instance.activePlayers.ContainsKey(param_0))
            return true;

        PlayerManager player = GameManager.Instance.activePlayers[param_0];
        return player == null || !player.dead;
    }
}