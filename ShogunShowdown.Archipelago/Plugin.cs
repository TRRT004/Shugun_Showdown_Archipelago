using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;
using ShogunShowdown.Archipelago.UI;
using UnityEngine;

namespace ShogunShowdown.Archipelago;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger = null!;
    internal static Plugin Instance { get; private set; } = null!;

    internal PluginConfig PluginConfig { get; private set; } = null!;
    internal ArchipelagoClient Client { get; private set; } = null!;
    internal ApSaveData ApState { get; private set; } = new();
    internal ConnectionUI ConnectionUI { get; private set; } = null!;
    internal ArchipelagoChatUI ChatUI { get; private set; } = null!;
    internal NotificationBridge NotificationBridge { get; private set; } = null!;

    private Harmony? _harmony;
    private bool _autoConnectAttempted;

    private void Awake()
    {
        Instance = this;
        Logger = base.Logger;

        PluginConfig = new PluginConfig(Config);
        Client = new ArchipelagoClient();
        ConnectionUI = new ConnectionUI(PluginConfig, Client);
        ChatUI = new ArchipelagoChatUI(Client);
        NotificationBridge = new NotificationBridge(PluginConfig, Client);

        Client.OnConnected += HandleConnected;
        Client.OnDisconnected += HandleDisconnected;

        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} v{MyPluginInfo.PLUGIN_VERSION} is loaded!");
    }

    private void HandleConnected(SlotData slotData, string seed, string slot)
    {
        ApState = ApSaveData.LoadOrCreate(seed, slot);
        SaveIsolationPatches.ActivateApProfile(seed, slot);
        ChatUI.PushSystemNotice($"Connected to Archipelago ({slot} @ {seed}). AP save active.");
    }

    private void HandleDisconnected(string reason)
    {
        SaveIsolationPatches.DeactivateApProfile();
        ApState = new ApSaveData();
        ChatUI.PushSystemNotice($"Disconnected from Archipelago ({reason}). Restored vanilla save.", "#FA8072");
    }

    private void Update()
    {
        Client.DrainMainThreadQueue();

        if (!_autoConnectAttempted && PluginConfig.AutoConnect.Value && SaveDataManager.Instance != null)
        {
            _autoConnectAttempted = true;
            Client.Connect(
                PluginConfig.Host.Value,
                PluginConfig.Port.Value,
                PluginConfig.SlotName.Value,
                PluginConfig.Password.Value
            );
        }

        if (Input.GetKeyDown(PluginConfig.ToggleConnectionUiKey.Value))
        {
            ConnectionUI.Toggle();
        }

        if (Input.GetKeyDown(PluginConfig.ToggleChatUiKey.Value))
        {
            ChatUI.ToggleExpanded();
        }
    }

    private void OnGUI()
    {
        ConnectionUI.OnGUI();
        ChatUI.OnGUI();
    }
}
