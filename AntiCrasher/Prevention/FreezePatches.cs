using CrabDevKit.Intermediary;
using HarmonyLib;

namespace AntiCrasher.Prevention;

internal static class FreezePatches
{
    private static bool IsRoundFrozen()
    {
        if (!GameManager.Instance)
            return false;

        GameModeData_GameModeType type = LobbyManager.Instance.gameMode.type;
        return type != GameModeData_GameModeType.Waiting &&
            type != GameModeData_GameModeType.Practice &&
            GameManager.Instance.gameMode.modeState == GameMode_ModeState.Freeze;
    }

    private static bool IsClientFrozen(ulong clientId)
        => IsRoundFrozen() && GameManager.Instance.activePlayers.ContainsKey(clientId);

    private static bool AllowUnlessFrozen(ulong clientId, FlagReason reason)
    {
        if (!IsClientFrozen(clientId))
            return true;

        AntiCrasher.Instance.Flag(clientId, reason);
        return false;
    }


    // Don't allow punching during the round's freeze
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PunchPlayer))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandlePunchPlayer(ulong param_0)
        => AllowUnlessFrozen(param_0, FlagReason.FrozenPunchPlayerPacket);

    // Don't allow damaging Tantan during the round's freeze
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.CrabDamage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleCrabDamage(ulong param_0)
        => AllowUnlessFrozen(param_0, FlagReason.FrozenCrabDamagePacket);

    // Don't allow pressing buttons during the round's freeze
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.ButtonPressed))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleButtonPressed(ulong param_0)
        => AllowUnlessFrozen(param_0, FlagReason.FrozenButtonPressedPacket);

    // Don't allow using vanilla items during the round's freeze
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.UseItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleUseItem(ulong param_0, Packet param_1)
    {
        if (!IsClientFrozen(param_0))
            return true;

        int initialReadPos = param_1.get_readPos();
        int itemId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (!VanillaContent.IsItemOf(itemId, VanillaContent.UsableItemClasses))
            return true;

        AntiCrasher.Instance.Flag(param_0, FlagReason.FrozenUseItemPacket);
        return false;
    }

    // Don't allow dropping vanilla items during the round's freeze
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.TryDropItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleTryDropItem(ulong param_0, Packet param_1)
    {
        if (!IsClientFrozen(param_0))
            return true;

        int initialReadPos = param_1.get_readPos();
        int itemId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (!VanillaContent.IsItemOf(itemId, VanillaContent.ItemClasses))
            return true;

        AntiCrasher.Instance.Flag(param_0, FlagReason.FrozenTryDropItemPacket);
        return false;
    }

    // Don't allow interacting during the round's freeze with vanilla objects only interacted with by input, unlike glass, which breaks on touch
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.TryInteract))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleTryInteract(ulong param_0, Packet param_1)
    {
        if (!IsClientFrozen(param_0))
            return true;

        int initialReadPos = param_1.get_readPos();
        int sharedId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (
            !SharedObjectManager.Instance.Contains(sharedId) ||
            !VanillaContent.IsExactlyAnyOf(SharedObjectManager.Instance.GetSharedObject(sharedId), VanillaContent.InputInteractableClasses)
        )
            return true;

        AntiCrasher.Instance.Flag(param_0, FlagReason.FrozenTryInteractPacket);
        return false;
    }

    // Don't allow hits with vanilla items during the round's freeze, while still taking damage from the map
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerDamage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandlePlayerDamage(ulong param_0, Packet param_1)
    {
        if (!IsClientFrozen(param_0))
            return true;

        int initialReadPos = param_1.get_readPos();
        param_1.ReadUlong(true); // otherClientId, discard
        param_1.ReadInt(true); // damage, discard
        param_1.ReadVector3(true); // direction, discard
        int itemId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (itemId < 0 || !VanillaContent.IsItemOf(itemId, VanillaContent.UsableItemClasses))
            return true;

        AntiCrasher.Instance.Flag(param_0, FlagReason.FrozenPlayerDamagePacket);
        return false;
    }
}