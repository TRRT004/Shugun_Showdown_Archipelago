using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using ProgressionEnums;
using TileEnums;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class QoLPatches
{
    private static readonly ConditionalWeakTable<BossHealthBar, string> BossBaseNames = new();
    private static bool _updatingBossHpName;
    private static Vector3 _mapScrollOffset;
    private static bool _isDraggingMap;
    private static Vector3 _lastMousePos;
    private static MapLocation? _lastKeyboardTarget;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(GameOverScreen), nameof(GameOverScreen.Continue))]
    private static bool GameOverScreenContinuePrefix(GameOverScreen __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.SkipPostVictoryCutscenes)
        {
            return true;
        }

        var trav = Traverse.Create(__instance);
        var campButton = trav.Field("campButton").GetValue<MyButton>();
        var restartButton = trav.Field("restartButton").GetValue<MyButton>();
        campButton?.Disappear();
        if (restartButton != null && restartButton.gameObject.activeSelf)
        {
            restartButton.Disappear();
        }

        SceneLoader.Instance.LoadScene("ResetGameState", fadeOutMusic: true);
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(BossHealthBar), nameof(BossHealthBar.Name), MethodType.Setter)]
    private static void BossHealthBarNameSetterPostfix(BossHealthBar __instance, string value)
    {
        if (_updatingBossHpName)
        {
            return;
        }
        BossBaseNames.Remove(__instance);
        BossBaseNames.Add(__instance, value ?? string.Empty);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(BossHealthBar), nameof(BossHealthBar.UpdateHealth))]
    private static void BossHealthBarUpdateHealthPostfix(BossHealthBar __instance, int maxHP, int hp)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.ShowBossHp)
        {
            return;
        }

        if (!BossBaseNames.TryGetValue(__instance, out string baseName))
        {
            return;
        }

        _updatingBossHpName = true;
        try
        {
            __instance.Name = $"{baseName} ({Mathf.Max(0, hp)}/{maxHP})";
        }
        finally
        {
            _updatingBossHpName = false;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(BossRoom), nameof(BossRoom.Begin))]
    private static void BossRoomBeginPostfix(BossRoom __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || __instance.Boss == null || __instance.bossHealthBar == null)
        {
            return;
        }

        if (Plugin.Instance.Client.ActiveSlotData.ShowBossHp)
        {
            __instance.bossHealthBar.UpdateHealth(__instance.Boss.AgentStats.maxHP, __instance.Boss.AgentStats.HP);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CorruptedSoulBossRoom), nameof(CorruptedSoulBossRoom.Begin))]
    private static void CorruptedSoulBossRoomBeginPostfix(CorruptedSoulBossRoom __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.ShowCorruptedSoulHp)
        {
            return;
        }

        if (__instance.bossHealthBar != null && __instance.Boss != null)
        {
            __instance.bossHealthBar.gameObject.SetActive(true);
            __instance.bossHealthBar.UpdateHealth(__instance.Boss.AgentStats.maxHP, __instance.Boss.AgentStats.HP);
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(StartingDeckSelection), nameof(StartingDeckSelection.RerollDeck))]
    private static bool RerollDeckPrefix(StartingDeckSelection __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.FreeRandomDeckReroll)
        {
            return true;
        }

        var trav = Traverse.Create(__instance);
        var rerollPrice = trav.Field("rerollPrice").GetValue<Price>();
        var rerollDeckButton = trav.Field("rerollDeckButton").GetValue<MyButton>();

        SoundEffectsManager.Instance?.Play("Reroll");
        SoundEffectsManager.Instance?.Play("NewTilePicked");

        if (rerollPrice != null)
        {
            rerollPrice.Value = 0;
        }
        if (rerollDeckButton != null)
        {
            rerollDeckButton.Interactable = true;
        }

        trav.Method("DestroyTilesAndReInitializeHand").GetValue();
        List<AttackEnum> randomDeck = StartingDeckSelection.GenerateAndSaveNewRandomDeck(-1);
        trav.Method("InstantiateDeckAndAddToHand", randomDeck).GetValue();
        EffectsManager.Instance?.CreateInGameEffect("SwitchDeckEffect", TilesManager.Instance.hand.transform);
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(StartingDeckSelection), "RerollDeckUISetVisible")]
    private static void RerollDeckUISetVisiblePostfix(StartingDeckSelection __instance, bool visible)
    {
        if (!visible || !SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.FreeRandomDeckReroll)
        {
            return;
        }

        var trav = Traverse.Create(__instance);
        var rerollPrice = trav.Field("rerollPrice").GetValue<Price>();
        var rerollDeckButton = trav.Field("rerollDeckButton").GetValue<MyButton>();

        if (rerollPrice != null)
        {
            rerollPrice.Value = 0;
        }
        if (rerollDeckButton != null)
        {
            rerollDeckButton.Interactable = true;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CombatSceneManager), "FirstUpdateInitializations")]
    private static void FirstUpdateInitializationsPostfix()
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return;
        }
        if (Progression.Instance != null && Progression.Instance.CurrentLocation.locationEnum != LocationEnum.Camp && !Globals.Tutorial)
        {
            Plugin.Instance.UndoManager.OnRunStarted(Globals.ContinueRun);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CombatSceneManager), "SaveRunProgress")]
    private static void SaveRunProgressPostfix()
    {
        if (!SaveIsolationPatches.IsApProfileActive || SaveDataManager.Instance == null)
        {
            return;
        }
        Plugin.Instance.UndoManager.CaptureCombatSnapshot(SaveDataManager.Instance.runSaveData);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CombatRoom), nameof(CombatRoom.Begin))]
    private static void CombatRoomBeginPostfix(CombatRoom __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return;
        }

        bool loadedFromSave = Traverse.Create(__instance).Property("RoomWasLoadedFromSaveData").GetValue<bool>();
        if (!loadedFromSave)
        {
            Plugin.Instance.UndoManager.ClearRoomHistory();
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Room), nameof(Room.End))]
    private static void RoomEndPostfix()
    {
        Plugin.Instance.UndoManager.ClearRoomHistory();
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Notifications), "PushNotification")]
    private static bool NotificationsPushPrefix(Notifications __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return true;
        }

        var trav = Traverse.Create(__instance);
        var notifications = trav.Field("notifications").GetValue<List<string>>();
        bool inProgress = trav.Field("notificationInProgress").GetValue<bool>();
        if (notifications != null && inProgress)
        {
            __instance.StopAllCoroutines();
            notifications.Clear();
            trav.Field("notificationInProgress").SetValue(false);
        }

        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MapLocation), nameof(MapLocation.Initialize))]
    private static void MapLocationInitializePrefix(MapLocation __instance)
    {
        if (SaveIsolationPatches.IsApProfileActive && Plugin.Instance.Client.ActiveSlotData.RevealMap)
        {
            __instance.InitiallyUncovered = true;
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Map), "GetVisibleUncoveredLocations")]
    private static bool MapGetVisibleUncoveredLocationsPrefix(Map __instance, ref List<MapLocation> __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RevealMap)
        {
            return true;
        }

        var result = new List<MapLocation>();
        foreach (var loc in __instance.MapLocations)
        {
            if (loc != null && loc.Uncovered)
            {
                result.Add(loc);
            }
        }
        __result = result;
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MapLocation), nameof(MapLocation.Select))]
    private static void MapLocationSelectPostfix(MapLocation __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RevealMap)
        {
            return;
        }

        var infoBox = Traverse.Create(__instance).Field("infoBoxActivator").GetValue<InfoBoxActivator>();
        if (__instance.Uncovered && infoBox != null && !infoBox.InfoBoxIsOpen)
        {
            infoBox.Open();
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MapLocation), nameof(MapLocation.Deselect))]
    private static void MapLocationDeselectPostfix(MapLocation __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RevealMap)
        {
            return;
        }

        var infoBox = Traverse.Create(__instance).Field("infoBoxActivator").GetValue<InfoBoxActivator>();
        if (__instance.Uncovered && infoBox != null && infoBox.InfoBoxIsOpen)
        {
            infoBox.ForceOpen = false;
            infoBox.Close();
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MapScreen), nameof(MapScreen.Activate))]
    private static void MapScreenActivatePrefix()
    {
        _mapScrollOffset = Vector3.zero;
        _isDraggingMap = false;
        _lastKeyboardTarget = null;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MapScreen), nameof(MapScreen.CloseMap))]
    private static void MapScreenClosePrefix()
    {
        _mapScrollOffset = Vector3.zero;
        _isDraggingMap = false;
        _lastKeyboardTarget = null;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MapScreen), "TargetMapPosition", MethodType.Getter)]
    private static void MapScreenTargetMapPositionPostfix(MapScreen __instance, ref Vector3 __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RevealMap)
        {
            return;
        }
        if (__instance.map == null || __instance.map.CurrentMovingToMapLocation != null)
        {
            return;
        }

        if (_mapScrollOffset != Vector3.zero)
        {
            __result += _mapScrollOffset;
        }
        else if (_lastKeyboardTarget != null && _lastKeyboardTarget.FocusPoint != null)
        {
            __result = -_lastKeyboardTarget.FocusPoint.localPosition;
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MapScreen), "Update")]
    private static void MapScreenUpdatePrefix(MapScreen __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RevealMap)
        {
            return;
        }
        if (__instance.container == null || !__instance.container.activeSelf || __instance.IsInTransition)
        {
            return;
        }
        if (__instance.map != null && __instance.map.CurrentMovingToMapLocation != null)
        {
            _mapScrollOffset = Vector3.zero;
            _isDraggingMap = false;
            _lastKeyboardTarget = null;
            return;
        }

        var currentSelected = __instance.map?.SelectedTarget as MapLocation;
        if (currentSelected != _lastKeyboardTarget)
        {
            _lastKeyboardTarget = currentSelected;
            _mapScrollOffset = Vector3.zero;
        }

        float scrollY = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scrollY) > 0.01f)
        {
            if (_mapScrollOffset == Vector3.zero && _lastKeyboardTarget != null && __instance.map?.CurrentMapLocation != null)
            {
                _mapScrollOffset = -_lastKeyboardTarget.FocusPoint.localPosition - (-__instance.map.CurrentMapLocation.FocusPoint.localPosition);
            }
            Vector3 delta = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                ? new Vector3(-scrollY * 1.6f, 0f, 0f)
                : new Vector3(0f, -scrollY * 1.6f, 0f);
            _mapScrollOffset += delta;
            ClampMapScrollOffset(__instance);
        }

        if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
        {
            if (_mapScrollOffset == Vector3.zero && _lastKeyboardTarget != null && __instance.map?.CurrentMapLocation != null)
            {
                _mapScrollOffset = -_lastKeyboardTarget.FocusPoint.localPosition - (-__instance.map.CurrentMapLocation.FocusPoint.localPosition);
            }
            _isDraggingMap = true;
            _lastMousePos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
        {
            _isDraggingMap = false;
        }
        else if (_isDraggingMap && (Input.GetMouseButton(1) || Input.GetMouseButton(2)))
        {
            Vector3 mouseDelta = Input.mousePosition - _lastMousePos;
            _lastMousePos = Input.mousePosition;
            _mapScrollOffset += new Vector3(mouseDelta.x * 0.025f, mouseDelta.y * 0.025f, 0f);
            ClampMapScrollOffset(__instance);
        }

        // Scale panSpeed dynamically with distance so long jumps catch up quickly.
        var trav = Traverse.Create(__instance);
        Vector3 mapPos = trav.Field("mapPosition").GetValue<Vector3>();
        Vector3 targetPos = trav.Property("TargetMapPosition").GetValue<Vector3>();
        float dist = Vector3.Distance(mapPos, targetPos);
        trav.Field("panSpeed").SetValue(Mathf.Max(10f, dist * 7f));
    }

    private static void ClampMapScrollOffset(MapScreen mapScreen)
    {
        if (mapScreen.map == null || mapScreen.map.CurrentMapLocation == null || mapScreen.map.MapLocations == null)
        {
            return;
        }

        Vector3 baseTarget = -mapScreen.map.CurrentMapLocation.FocusPoint.localPosition;
        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (var loc in mapScreen.map.MapLocations)
        {
            if (loc == null || loc.FocusPoint == null) continue;
            Vector3 target = -loc.FocusPoint.localPosition;
            if (target.x < minX) minX = target.x;
            if (target.x > maxX) maxX = target.x;
            if (target.y < minY) minY = target.y;
            if (target.y > maxY) maxY = target.y;
        }

        if (minX > maxX || minY > maxY)
        {
            return;
        }

        Vector3 desired = baseTarget + _mapScrollOffset;
        desired.x = Mathf.Clamp(desired.x, minX - 2f, maxX + 2f);
        desired.y = Mathf.Clamp(desired.y, minY - 2f, maxY + 2f);
        _mapScrollOffset = desired - baseTarget;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CombatSceneManager), nameof(CombatSceneManager.GameOver))]
    private static void GameOverPostfix()
    {
        Plugin.Instance.UndoManager.OnRunEnded();
    }
}
