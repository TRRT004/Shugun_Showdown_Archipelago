using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Gameplay;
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
    internal SpriteLoader SpriteLoader { get; private set; } = null!;
    internal ShopScoutCache ShopScoutCache { get; private set; } = null!;
    internal ItemReceiver ItemReceiver { get; private set; } = null!;
    internal DeferredDeliveryManager DeferredDelivery { get; private set; } = null!;
    internal CheckTracker CheckTracker { get; private set; } = null!;
    internal GoalAndDeathLinkManager GoalAndDeathLink { get; private set; } = null!;
    internal ConnectionUI ConnectionUI { get; private set; } = null!;
    internal ArchipelagoChatUI ChatUI { get; private set; } = null!;
    internal DeliveryQueueHUD DeliveryQueueHUD { get; private set; } = null!;
    internal NotificationBridge NotificationBridge { get; private set; } = null!;

    private Harmony? _harmony;
    private bool _autoConnectAttempted;

    private void Awake()
    {
        Instance = this;
        Logger = base.Logger;

        PluginConfig = new PluginConfig(Config);
        Client = new ArchipelagoClient();
        SpriteLoader = new SpriteLoader(PluginConfig);
        ShopScoutCache = new ShopScoutCache(Client, SpriteLoader);
        ItemReceiver = new ItemReceiver(Client);
        DeferredDelivery = new DeferredDeliveryManager();
        CheckTracker = new CheckTracker(Client);
        GoalAndDeathLink = new GoalAndDeathLinkManager(Client);
        ConnectionUI = new ConnectionUI(PluginConfig, Client);
        ChatUI = new ArchipelagoChatUI(Client);
        DeliveryQueueHUD = new DeliveryQueueHUD(PluginConfig, DeferredDelivery);
        NotificationBridge = new NotificationBridge(PluginConfig, Client);

        Client.OnConnected += HandleConnected;
        Client.OnDisconnected += HandleDisconnected;
        Client.OnItemsUpdated += HandleItemsUpdated;

        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} v{MyPluginInfo.PLUGIN_VERSION} is loaded!");
    }

    private void HandleConnected(SlotData slotData, string seed, string slot)
    {
        ConnectionUI.CloseWithoutRestoringMenu();
        ApState = ApSaveData.LoadOrCreate(seed, slot);
        SaveIsolationPatches.ActivateApProfile(seed, slot);
        DeferredDelivery.ResetCounters(slotData);
        DeferredDelivery.EnsureSubscribed();
        CheckTracker.EnsureSubscribed();
        GoalAndDeathLink.ResetForNewSession();
        GoalAndDeathLink.EnsureSubscribed();
        ShopScoutCache.ScoutAllShops(slotData.RandomizeShopUpgrades);
        ItemReceiver.ProcessPendingItems(ApState);
        GoalAndDeathLink.EvaluateGoal();
        ChatUI.PushSystemNotice($"Connected to Archipelago ({slot} @ {seed}). AP save active.");
    }

    private void HandleItemsUpdated()
    {
        if (Client.IsConnected)
        {
            ItemReceiver.ProcessPendingItems(ApState);
        }
    }

    private void HandleDisconnected(string reason)
    {
        ShopScoutCache.Clear();
        SaveIsolationPatches.DeactivateApProfile();
        ApState = new ApSaveData();
        ChatUI.PushSystemNotice($"Disconnected from Archipelago ({reason}). Restored vanilla save.", "#FA8072");
    }

    private void Update()
    {
        Client.DrainMainThreadQueue();
        DeferredDelivery.EnsureSubscribed();
        CheckTracker.EnsureSubscribed();
        GoalAndDeathLink.EnsureSubscribed();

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

        if (ConnectionUI.Visible && Input.GetKeyDown(KeyCode.Escape))
        {
            ConnectionUI.CloseToTitleMenu();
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
        DeliveryQueueHUD.OnGUI();
    }
}
