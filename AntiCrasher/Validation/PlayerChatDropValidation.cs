using HarmonyLib;
using SteamworksNative;
using System;

namespace AntiCrasher.Validation;

internal static class PlayerChatDropValidation
{
    // Don't do rich text on player names in player chat drops
    private static bool _shouldNotParse = false;

    [HarmonyPatch(typeof(Deobf_SteamInventory), nameof(Deobf_SteamInventory.PlayerChatDrop))]
    [HarmonyPrefix]
    internal static void PreDeobf_SteamInventoryPlayerChatDrop()
    {
        _shouldNotParse = true;
    }
    [HarmonyPatch(typeof(Deobf_SteamInventory), nameof(Deobf_SteamInventory.PlayerChatDrop))]
    [HarmonyFinalizer]
    internal static void FinalDeobf_SteamInventoryPlayerChatDrop()
    {
        _shouldNotParse = false;
    }

    [HarmonyPatch(typeof(SteamFriends), nameof(SteamFriends.GetFriendPersonaName))]
    [HarmonyPostfix]
    internal static void PostSteamFriendsGetFriendPersonaName(ref string __result)
    {
        if (!_shouldNotParse)
            return;

        _shouldNotParse = false;
        __result = $"<noparse>{__result.Replace("noparse", "")}</noparse>";
    }


    // Don't accept player chat drops from players that just recently got a drop
    private static readonly RateLimiter<ulong> _chatDropLimiter = new(TimeSpan.FromSeconds(0.5), 1);

    // Don't accept player chat drops from players with potential rich text in their names
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerDropSerialized))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerDropSerialized(ulong param_0, Packet param_1)
    {
        if (!CosmeticsValidation.IsSerializedLengthValid(param_1) || !_chatDropLimiter.TryUse(param_0))
            return false;
        
        string name = SteamFriends.GetFriendPersonaName(new(param_0));
        int start = name.IndexOf('<');
        if (start == -1 || start + 1 >= name.Length)
            return true;

        int end = name.IndexOf(">", start + 1);
        return end == -1;
    }
}