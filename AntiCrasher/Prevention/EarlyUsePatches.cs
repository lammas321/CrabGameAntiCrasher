using CrabDevKit.Intermediary;
using HarmonyLib;
using System;
using System.Collections.Generic;

namespace AntiCrasher.Prevention;

internal static class EarlyUsePatches
{
    private static readonly TimeSpan EquipDelay = TimeSpan.FromSeconds(0.5);
    private static readonly TimeSpan EquipDelaySlack = TimeSpan.FromSeconds(0.1);


    private static readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private static readonly Dictionary<(ulong ClientId, int ItemId), TimeSpan> _giveTimes = [];


    private static void RecordGiven(ulong clientId, int itemId)
    {
        _giveTimes[(clientId, itemId)] = _clock.Elapsed;
    }


    // Note when the host tells a client it has an item, which vanilla clients equip on arrival when it lands in hand
    [HarmonyPatch(typeof(ServerSend), nameof(ServerSend.ForceGiveItem))]
    [HarmonyPrefix]
    internal static void PreServerSendForceGiveItem(ulong param_0, int param_1)
    {
        RecordGiven(param_0, param_1);
    }

    [HarmonyPatch(typeof(ServerSend), nameof(ServerSend.Interact))]
    [HarmonyPrefix]
    internal static void PreServerSendInteract(ulong param_0, int param_1)
    {
        if (!SharedObjectManager.Instance.Contains(param_1))
            return;

        ItemPrefab item = SharedObjectManager.Instance.GetSharedObject(param_1).GetComponent<ItemPrefab>();
        if (item != null && item.itemData != null)
            RecordGiven(param_0, item.itemData.itemID);
    }


    // Don't allow using a vanilla item sooner after the host gave it than vanilla clients can, allowing for how far into a frame they handled getting it
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.UseItem))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Prevention)]
    internal static bool PreServerHandleUseItem(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();
        int itemId = param_1.ReadInt(true);
        param_1.set_readPos(initialReadPos);

        if (
            !_giveTimes.TryGetValue((param_0, itemId), out TimeSpan givenTime) ||
            _clock.Elapsed - givenTime >= EquipDelay - EquipDelaySlack ||
            !VanillaContent.IsItemOf(itemId, VanillaContent.UsableItemClasses)
        )
            return true;

        return false;
    }
}