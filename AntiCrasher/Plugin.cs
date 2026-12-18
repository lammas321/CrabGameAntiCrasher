using AntiCrasher.Networking;
using AntiCrasher.Prevention;
using AntiCrasher.Validation;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.IL2CPP;
using CrabDevKit.Intermediary;
using HarmonyLib;
using SteamworksNative;
using System.Globalization;

namespace AntiCrasher;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("lammas123.CrabDevKit")]
[BepInDependency("lammas123.PersistentData", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class AntiCrasher : BasePlugin
{
    internal static AntiCrasher Instance;

    public ConfigEntry<bool> ChatFlags { get; private set; }
    public ConfigEntry<bool> PersistentDataBan { get; private set; }
    public ConfigEntry<bool> PacketLogging { get; private set; }

    public override void Load()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        Instance = this;


        ChatFlags = Config.Bind(
            "AntiCrasher", "ChatFlags", defaultValue: true,
            description: "Whether to notify you about the Anti Crasher being flagged in the chatbox or not. You'll still be able to check for flags in the console or LogOutput.txt."
        );
        
        PersistentDataBan = Config.Bind(
            "AntiCrasher", "PersistentDataBans", defaultValue: false,
            description: "If flagged crashers should be permanently banned via PersistentData if it's installed."
        );
        
        PacketLogging = Config.Bind(
            "AntiCrasher", "PacketLogging", defaultValue: false,
            description: "If all received packets should be logged to PacketLog.txt at the root of your BepInEx directory."
        );


        LobbyTracker.Init();
        SessionVerifier.Init();
        PacketDrainer.Init();
        PacketLogger.Init();


        Harmony harmony = new(MyPluginInfo.PLUGIN_NAME);

        harmony.PatchAll(typeof(AntiShadowPatches));
        harmony.PatchAll(typeof(AntiWeaponSpawnerPatches));
        harmony.PatchAll(typeof(EarlyUsePatches));
        harmony.PatchAll(typeof(FreezePatches));
        harmony.PatchAll(typeof(InteractLimitPatches));
        harmony.PatchAll(typeof(PlayerStatePatches));
        harmony.PatchAll(typeof(SpawnRequestPatches));
        harmony.PatchAll(typeof(StateThrottlePatches));
        harmony.PatchAll(typeof(UseRatePatches));

        harmony.PatchAll(typeof(ButtonValidation));
        harmony.PatchAll(typeof(ChatboxValidation));
        harmony.PatchAll(typeof(CosmeticsValidation));
        harmony.PatchAll(typeof(DamageValidation));
        harmony.PatchAll(typeof(ItemValidation));
        harmony.PatchAll(typeof(PacketValidation));
        harmony.PatchAll(typeof(PlayerChatDropValidation));
        harmony.PatchAll(typeof(PlayerMovementValidation));


        Log.LogInfo($"Initialized [{MyPluginInfo.PLUGIN_NAME} {BuildInfo.VERSION}]");
    }


    internal void Flag(ulong clientId, FlagReason reason, bool blockOffender = true)
    {
        string clientName = SteamFriends.GetFriendPersonaName(new(clientId));
        Log.LogInfo($"Flagged {clientName} ({clientId}) for: {reason}");

        if (ChatFlags.Value && Chatbox.Instance)
            Chatbox.Instance.AppendMessage(0ul, reason.ToString(), $"AntiCrasher Flagged {clientName} for");


        if (!blockOffender || !SteamManager.Instance.IsLobbyOwner() || clientId == SteamManager.Instance.get_PlayerSteamId().m_SteamID)
        {
            if (blockOffender && clientId != SteamManager.Instance.get_PlayerSteamId().m_SteamID)
            {
                if (clientId == SteamManager.Instance.originalLobbyOwnerId.m_SteamID)
                {
                    SteamManager.Instance.LeaveLobby();
                    Prompt.Instance.NewPrompt("Anti Crasher", $"The host was flagged for {reason}, left lobby.");
                    return;
                }

                LobbyTracker.blockedMembers.Add(clientId);
                SteamManager.Instance.StopP2P(new(clientId));
            }

            return;
        }

        
        if (PersistentDataBan.Value && PersistentDataCompatibility.Enabled)
            PersistentDataCompatibility.SetClientData(clientId, "Banned", $"[AntiCrasher] detected: {reason}");

        LobbyTracker.blockedMembers.Add(clientId);
        LobbyManager.Instance.BanPlayer(clientId);
    }
}