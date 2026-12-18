using HarmonyLib;
using SteamworksNative;
using UnityEngine;

namespace AntiCrasher.Prevention;

internal static class AntiShadowPatches
{
    // Forces players hiding with ShadowMod (or having just recently joined) to be listed in the player list
    [HarmonyPatch(typeof(PlayerList), nameof(PlayerList.UpdateList))]
    [HarmonyPostfix]
    internal static void PostPlayerListUpdateList(PlayerList __instance)
    {
        if (!__instance.parent.activeInHierarchy || !SteamManager.Instance.IsLobbyOwner())
            return;

        foreach (Client client in LobbyManager.Instance.GetClients())
        {
            if (client.field_Public_CSteamID_0 == CSteamID.Nil || __instance.field_Private_Dictionary_2_UInt64_MonoBehaviourPublicRabaicRaTeusscTepiObUnique_0.ContainsKey(client.field_Public_CSteamID_0.m_SteamID))
                continue;

            PlayerListingPrefab playerListPlayer = UnityEngine.Object.Instantiate(__instance.namePrefab, __instance.contentParent).GetComponent<PlayerListingPrefab>();
            __instance.field_Private_Dictionary_2_UInt64_MonoBehaviourPublicRabaicRaTeusscTepiObUnique_0.Add(client.field_Public_CSteamID_0.m_SteamID, playerListPlayer);

            playerListPlayer.username.text = Chatbox.RemoveRichText(SteamFriends.GetFriendPersonaName(client.field_Public_CSteamID_0));
            if (GameManager.Instance.activePlayers.ContainsKey(client.field_Public_CSteamID_0.m_SteamID))
                playerListPlayer.SetPlayer(GameManager.Instance.activePlayers[client.field_Public_CSteamID_0.m_SteamID]);
            else
                playerListPlayer.SetSpectator(client.field_Public_CSteamID_0.m_SteamID);

            playerListPlayer.background.color = Color.yellow;
            playerListPlayer.icon.color = Color.yellow;
        }
    }
}