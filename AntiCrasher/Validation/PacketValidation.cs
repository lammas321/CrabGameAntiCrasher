using AntiCrasher.Networking;
using CrabDevKit.Intermediary;
using HarmonyLib;
using Il2CppSystem.Runtime.InteropServices;
using SteamworksNative;
using System;
using UnhollowerBaseLib;

namespace AntiCrasher.Validation;

internal static class PacketValidation
{
    private const int MIN_PACKET_SIZE = 8;

    // Check for invalid packets
    [HarmonyPatch(typeof(SteamPacketManager), nameof(SteamPacketManager.Method_Private_Static_Void_SteamNetworkingMessage_t_Int32_0))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.PacketGate)]
    internal static bool PreSteamPacketManagerHandlePacket(SteamNetworkingMessage_t param_0, int param_1)
    {
        PacketDrainer.TotalHandledPackets++;

        ulong clientId = param_0.m_identityPeer.GetSteamID64();
        if (!SessionVerifier.IsValid(clientId)) // Discard packet and stop P2P with sender, receiving a packet from someone not in the same lobby
        {
            SteamManager.Instance.StopP2P(new(clientId));
            PacketLogger.EnqueuePacket(clientId, -1, PacketDrainer.TotalHandledPackets, []);
            return false;
        }

        int size = param_0.m_cbSize;
        if (size < MIN_PACKET_SIZE) // Discard short packet, will always throw an exception when the game tries to handle it
        {
            AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidPacketLength);
            PacketLogger.EnqueuePacket(clientId, -2, PacketDrainer.TotalHandledPackets, []);
            return false;
        }


        Il2CppStructArray<byte> data = new(size);
        Marshal.Copy(param_0.m_pData, data, 0, size);

        Packet packet = new();
        packet.SetBytes(data);

        packet.ReadInt(true); // length, discard
        int type = packet.ReadInt(true);

        PacketLogger.EnqueuePacket(clientId, param_1, PacketDrainer.TotalHandledPackets, data);


        // Flag invalid packet types
        if ((SteamPacketManager_NetworkChannel)param_1 == SteamPacketManager_NetworkChannel.ToServer)
        {
            if (!Enum.IsDefined(typeof(ClientPackets), type))
            {
                AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidClientPacketType);
                return false;
            }

            switch ((ClientPackets)type)
            {
                case ClientPackets.welcomeReceived: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedWelcomeReceivedPacket); return false;
                case ClientPackets.pingPong: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedPingPongPacket); return false;
                case ClientPackets.lobbyVisualsChangeColor: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedColorChangeRequestPacket); return false;
                case ClientPackets.gameStartedCooldown: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedRequestGameStartedCooldownPacket); return false;
                case ClientPackets.voiceData: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedVoiceDataPacket); return false;
                case ClientPackets.physicsObjectSnapshot: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedPhysicsObjectSnapshotPacket); return false;
                case ClientPackets.syncObject: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedSyncObjectPacket); return false;
                case ClientPackets.buyItem: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedTryBuyItemPacket); return false;
                case ClientPackets.playerReload: return false;
            }
        }
        else
        {
            if (!Enum.IsDefined(typeof(ServerPackets), type))
            {
                AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidServerPacketType);
                return false;
            }

            if (clientId != SteamManager.Instance.get_lobbyOwnerSteamId().m_SteamID)
            {
                if ((ServerPackets)type == ServerPackets.sendSerializedInventory || (ServerPackets)type == ServerPackets.sendSerializedDrop)
                    AntiCrasher.Instance.Flag(clientId, FlagReason.UnauthorizedServerPacketFromNonHost);
                return false;
            }

            switch ((ServerPackets)type)
            {
                case ServerPackets.welcome: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedWelcomePacketFromHost, blockOffender: false); return false;
                case ServerPackets.pingPong: return false;
                case ServerPackets.lobbyVisualsChangeColor: return false;
                case ServerPackets.lobbyMapUpdate: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedLobbyMapUpdatePacketFromHost, blockOffender: false); return false;
                case ServerPackets.lobbyStart: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedLobbyStartPacketFromHost, blockOffender: false); return false;
                case ServerPackets.sendToLobby: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedSendToLobbyPacketFromHost, blockOffender: false); return false;
                case ServerPackets.gameStartedCooldown: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedGameStartedCooldownPacketFromHost, blockOffender: false); return false;
                case ServerPackets.voiceData: AntiCrasher.Instance.Flag(clientId, FlagReason.UnusedVoiceDataPacketFromHost, blockOffender: false); return false;
                case ServerPackets.physicsObjectSnapshot: return false;
                case ServerPackets.playerReload: return false;
            }
        }

        return true;
    }
}