using CrabDevKit.Intermediary;
using HarmonyLib;
using SteamworksNative;
using System;

namespace AntiCrasher.Networking;

internal static class PacketDrainer
{
    private static int _maxHandledPackets;
    public static int TotalHandledPackets { get; set; }


    internal static void Init()
    {
        Harmony harmony = new($"{MyPluginInfo.PLUGIN_NAME}.{nameof(PacketDrainer)}");
        harmony.PatchAll(typeof(PacketDrainer));
    }


    // Ensure all packets are handled in the frame they're received, beyond the 70 message limit
    [HarmonyPatch(typeof(SteamPacketManager), nameof(SteamPacketManager.Update))]
    [HarmonyPostfix]
    internal static void PostSteamPacketManagerUpdate()
    {
        while (_maxHandledPackets == SteamPacketManagerExtensions.get_deobf_messagesToCheckFor())
        {
            AntiCrasher.Instance.Log.LogInfo("Handled 70 packets! Checking for more...");

            _maxHandledPackets = 0;
            SteamPacketManager.CheckForPackets();
        }
        TotalHandledPackets = 0;
    }

    [HarmonyPatch(typeof(SteamNetworkingMessages), nameof(SteamNetworkingMessages.ReceiveMessagesOnChannel))]
    [HarmonyPostfix]
    internal static void PostSteamNetworkingMessagesReceiveMessagesOnChannel(int __result, int nLocalChannel)
    {
        if ((nLocalChannel == (int)SteamPacketManager_NetworkChannel.ToClient || nLocalChannel == (int)SteamPacketManager_NetworkChannel.ToServer) && __result > _maxHandledPackets)
            _maxHandledPackets = __result;
    }


    // Exceptions thrown in HandlePacket are not caught by the base game, and leads to packets that would have been handled later in the same frame being lost
    // Here we catch the exception, but continue handling packets as though no error occured
    [HarmonyPatch(typeof(SteamPacketManager), nameof(SteamPacketManager.Method_Private_Static_Void_SteamNetworkingMessage_t_Int32_0))]
    [HarmonyFinalizer]
    internal static Exception FinalSteamPacketManagerHandlePacket(SteamNetworkingMessage_t param_0, int param_1, Exception __exception)
    {
        if (__exception != null)
            AntiCrasher.Instance.Log.LogError($"An exception occurred handling a {(SteamPacketManager_NetworkChannel)param_1} packet from {SteamFriends.GetFriendPersonaName(param_0.m_identityPeer.GetSteamID())} ({param_0.m_identityPeer.GetSteamID64()}):\n{__exception}");

        return null;
    }
}