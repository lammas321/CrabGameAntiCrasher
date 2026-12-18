using HarmonyLib;

namespace AntiCrasher.Validation;

internal static class ButtonValidation
{
    // Don't allow pressing buttons outside Bustling Buttons, the only mode whose map has them, which vanilla hosts throw on
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.ButtonPressed))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandleButtonPressed(ulong param_0)
    {
        if (!GameManager.Instance || GameManager.Instance.gameMode.TryCast<GameModeButtons>() != null)
            return true;

        if (GameManager.Instance.activePlayers.ContainsKey(param_0))
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidButtonPressedPacket);

        return false;
    }
}