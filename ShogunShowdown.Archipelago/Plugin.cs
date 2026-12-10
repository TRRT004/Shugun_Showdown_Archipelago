using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Gameplay;
using ShogunShowdown.Archipelago.Patches;
using ShogunShowdown.Archipelago.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShogunShowdown.Archipelago;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private sealed class ApRuntimeHost : MonoBehaviour
    {
        private void Update()
        {
            Instance?.TickUpdate();
        }

        private void OnGUI()
        {
            Instance?.RenderGUI();
        }

        private void OnApplicationQuit()
        {
            Instance?.HandleApplicationQuit();
        }
    }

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
    internal UndoManager UndoManager { get; private set; } = null!;
    internal ConnectionUI ConnectionUI { get; private set; } = null!;
    internal ArchipelagoChatUI ChatUI { get; private set; } = null!;
    internal DeliveryQueueHUD DeliveryQueueHUD { get; private set; } = null!;
    internal UndoHUD UndoHUD { get; private set; } = null!;
    internal NotificationBridge NotificationBridge { get; private set; } = null!;

    private Harmony? _harmony;
    private ApRuntimeHost? _runtimeHost;
    private bool _autoConnectAttempted;
    private bool _isShuttingDown;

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
        UndoManager = new UndoManager();
        ConnectionUI = new ConnectionUI(PluginConfig, Client);
        ChatUI = new ArchipelagoChatUI(PluginConfig, Client, HandleLocalChatCommand);
        DeliveryQueueHUD = new DeliveryQueueHUD(PluginConfig, DeferredDelivery);
        UndoHUD = new UndoHUD(PluginConfig, UndoManager);
        NotificationBridge = new NotificationBridge(PluginConfig, Client);

        Client.OnConnected += HandleConnected;
        Client.OnDisconnected += HandleDisconnected;
        Client.OnItemsUpdated += HandleItemsUpdated;

        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll();

        EnsureRuntimeHost();
        SceneManager.sceneLoaded += OnSceneLoaded;
        AppDomain.CurrentDomain.ProcessExit += (_, _) => HandleApplicationQuit();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} v{MyPluginInfo.PLUGIN_VERSION} is loaded!");
    }

    private void EnsureRuntimeHost()
    {
        if (_runtimeHost != null)
        {
            return;
        }

        var hostGo = new GameObject("ShogunShowdownArchipelagoHost")
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        DontDestroyOnLoad(hostGo);
        _runtimeHost = hostGo.AddComponent<ApRuntimeHost>();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureRuntimeHost();
    }

    internal void HandleApplicationQuit()
    {
        if (_isShuttingDown)
        {
            return;
        }
        _isShuttingDown = true;

        if (SaveIsolationPatches.IsApProfileActive)
        {
            ApState.Save();
        }

        Client.Shutdown();
    }

    private void HandleConnected(SlotData slotData, string seed, string slot)
    {
        ConnectionUI.CloseWithoutRestoringMenu();
        bool sameProfileReconnect = SaveIsolationPatches.IsApProfileActive
            && SaveIsolationPatches.ActiveSeed == seed
            && SaveIsolationPatches.ActiveSlot == slot;

        if (!sameProfileReconnect)
        {
            ApState = ApSaveData.LoadOrCreate(seed, slot);
            SaveIsolationPatches.ActivateApProfile(seed, slot);
            DeferredDelivery.ResetCounters(slotData);
            GoalAndDeathLink.ResetForNewSession();
        }

        ResyncSession(slotData);
        ChatUI.PushSystemNotice(
            sameProfileReconnect
                ? $"Reconnected to Archipelago ({slot} @ {seed})."
                : $"Connected to Archipelago ({slot} @ {seed}). AP save active."
        );
    }

    private void ResyncSession(SlotData slotData)
    {
        DeferredDelivery.EnsureSubscribed();
        CheckTracker.EnsureSubscribed();
        GoalAndDeathLink.EnsureSubscribed();
        ShopScoutCache.ScoutAllShops(slotData.RandomizeShopUpgrades);
        CheckTracker.ResyncSavedChecks(ApState, slotData);
        ItemReceiver.ProcessPendingItems(ApState);
        GoalAndDeathLink.EvaluateGoal();
    }

    private bool HandleLocalChatCommand(string command)
    {
        if (!Client.IsConnected)
        {
            ChatUI.PushSystemNotice("Not connected to Archipelago.", "#FA8072");
            return command is "/resync" or "/status" or "/goal";
        }

        switch (command)
        {
            case "/resync":
                ResyncSession(Client.ActiveSlotData);
                ChatUI.PushSystemNotice(
                    $"Resynced: {Client.CheckedLocationCount}/{Client.TotalLocationCount} checks, " +
                    $"{ApState.LastProcessedItemIndex}/{Client.ReceivedItemCount} items processed.",
                    "#00FF7F"
                );
                return true;

            case "/status":
                SlotData slot = Client.ActiveSlotData;
                ChatUI.PushSystemNotice(
                    $"Slot: {Client.SlotName} @ {Client.SeedName} | Checks: {Client.CheckedLocationCount}/{Client.TotalLocationCount} | " +
                    $"Items: {ApState.LastProcessedItemIndex}/{Client.ReceivedItemCount} | DeathLink: {(slot.DeathLink ? "On" : "Off")}",
                    "#87CEFA"
                );
                return true;

            case "/goal":
                GoalAndDeathLink.EvaluateGoal();
                ChatUI.PushSystemNotice($"Goal: {DescribeGoal(Client.ActiveSlotData)}", "#87CEFA");
                return true;

            default:
                return false;
        }
    }

    private static string DescribeGoal(SlotData slot) => slot.GoalType switch
    {
        0 => $"Beat the Shogun on Day {slot.GoalDay} with {slot.GoalHeroes} hero(es)",
        1 => $"Beat ??? (Corrupted Soul) on Day 7 with {slot.GoalHeroes} hero(es)",
        2 => $"Earn {slot.StampGoalCount} Red Stamp(s) ({slot.StampGoalMode})",
        3 => $"Earn {slot.StampGoalCount} Black Stamp(s) ({slot.StampGoalMode})",
        _ => $"GoalType {slot.GoalType}"
    };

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
        UndoManager.ClearRoomHistory();
        SaveIsolationPatches.DeactivateApProfile();
        ApState = new ApSaveData();
        ChatUI.PushSystemNotice($"Disconnected from Archipelago ({reason}). Restored vanilla save.", "#FA8072");
    }

    internal void TickUpdate()
    {
        Client.DrainMainThreadQueue();
        Client.TickReconnect();
        ConnectionUI.RefreshStatusIfNeeded();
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
    }

    internal void RenderGUI()
    {
        ConnectionUI.OnGUI();

        var ev = Event.current;
        if (ev != null && ev.type == EventType.KeyDown)
        {
            if (ConnectionUI.Visible && !ConnectionUI.IsEditing && ev.keyCode == KeyCode.Escape)
            {
                ConnectionUI.CloseToTitleMenu();
                ev.Use();
            }
            else if (ev.keyCode == PluginConfig.ToggleChatUiKey.Value)
            {
                ChatUI.ToggleExpanded();
                ev.Use();
            }
            else if (!ConnectionUI.Visible && !ChatUI.IsExpanded && ev.keyCode == PluginConfig.UndoKey.Value && UndoManager.CanUndoNow)
            {
                UndoManager.TryPerformUndo();
                ev.Use();
            }
        }

        ChatUI.OnGUI();
        DeliveryQueueHUD.OnGUI();
        UndoHUD.OnGUI();
    }
}
