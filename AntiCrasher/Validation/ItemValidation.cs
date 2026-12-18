using CrabDevKit.Intermediary;
using HarmonyLib;
using UnityEngine;

namespace AntiCrasher.Validation;

internal static class ItemValidation
{
    // Don't allow using vanilla items toward an invalid point or direction, which every other client aims what it draws of the use at
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.UseItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandleUseItem(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();
        int itemId = param_1.ReadInt(true);
        Vector3 aim = param_1.ReadVector3(true);
        param_1.set_readPos(initialReadPos);

        if (!aim.IsInvalid() || !VanillaContent.IsItemOf(itemId, VanillaContent.UsableItemClasses))
            return true;

        AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidUseItemPacket);
        return false;
    }

    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.UseItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreClientHandleUseItem(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();
        ulong clientId = param_0.ReadUlong(true);
        int itemId = param_0.ReadInt(true);
        Vector3 aim = param_0.ReadVector3(true);
        param_0.set_readPos(initialReadPos);

        if (!aim.IsInvalid() || !VanillaContent.IsItemOf(itemId, VanillaContent.UsableItemClasses))
            return true;

        AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidUseItemPacketFromHost, blockOffender: false);
        return false;
    }
}