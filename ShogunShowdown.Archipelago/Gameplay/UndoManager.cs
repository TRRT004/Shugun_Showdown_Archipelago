using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;

namespace ShogunShowdown.Archipelago.Gameplay;

public sealed class UndoManager
{
    private readonly Stack<string> _previousSnapshotsJson = new();
    private string? _currentSnapshotJson;
    private bool _isRestoringFromUndo;

    public int MaxCharges
    {
        get
        {
            if (!SaveIsolationPatches.IsApProfileActive)
            {
                return 0;
            }
            var slotData = Plugin.Instance.Client.ActiveSlotData;
            return Math.Min(slotData.MaxUndoCharges, slotData.StartingUndoCharges + Plugin.Instance.ApState.ExtraUndoMoves);
        }
    }

    public int RemainingCharges => SaveIsolationPatches.IsApProfileActive
        ? Math.Max(0, Plugin.Instance.ApState.RemainingUndoCharges)
        : 0;

    public bool CanUndoNow
    {
        get
        {
            if (!SaveIsolationPatches.IsApProfileActive || _isRestoringFromUndo)
            {
                return false;
            }
            if (MaxCharges <= 0 || RemainingCharges <= 0 || _previousSnapshotsJson.Count == 0)
            {
                return false;
            }
            if (Globals.InCamp || Globals.Tutorial)
            {
                return false;
            }
            if (CombatSceneManager.Instance == null || CombatManager.Instance == null)
            {
                return false;
            }
            if (!(CombatSceneManager.Instance.Room is CombatRoom))
            {
                return false;
            }
            return CombatManager.Instance.CombatInProgress
                && !CombatManager.Instance.TurnInProgress
                && CombatSceneManager.Instance.HeroIsAlive
                && TilesManager.Instance != null
                && TilesManager.Instance.CanInteractWithTiles;
        }
    }

    public void OnRunStarted(bool continuingRun)
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return;
        }

        if (_isRestoringFromUndo)
        {
            _isRestoringFromUndo = false;
            return;
        }

        var state = Plugin.Instance.ApState;
        if (!continuingRun || !state.UndoChargesInitializedForRun)
        {
            state.RemainingUndoCharges = MaxCharges;
            state.UndoChargesInitializedForRun = true;
            state.Save();
            ClearRoomHistory();
        }
    }

    public void OnRunEnded()
    {
        ClearRoomHistory();
        _isRestoringFromUndo = false;

        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return;
        }

        var state = Plugin.Instance.ApState;
        if (state.UndoChargesInitializedForRun || state.RemainingUndoCharges != 0)
        {
            state.UndoChargesInitializedForRun = false;
            state.RemainingUndoCharges = 0;
            state.Save();
        }
    }

    public void ClearRoomHistory()
    {
        _previousSnapshotsJson.Clear();
        _currentSnapshotJson = null;
    }

    public void CaptureCombatSnapshot(RunSaveData? runSaveData)
    {
        if (!SaveIsolationPatches.IsApProfileActive || runSaveData == null || MaxCharges <= 0)
        {
            return;
        }
        if (Globals.InCamp || Globals.Tutorial || CombatSceneManager.Instance == null || !(CombatSceneManager.Instance.Room is CombatRoom))
        {
            return;
        }
        if (_isRestoringFromUndo)
        {
            _isRestoringFromUndo = false;
            return;
        }

        try
        {
            string serialized = JsonConvert.SerializeObject(runSaveData);
            if (!string.IsNullOrEmpty(_currentSnapshotJson) && _currentSnapshotJson != serialized)
            {
                _previousSnapshotsJson.Push(_currentSnapshotJson);
            }
            _currentSnapshotJson = serialized;
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Failed to capture Undo snapshot: {ex.Message}");
        }
    }

    public bool TryPerformUndo()
    {
        if (!CanUndoNow)
        {
            return false;
        }

        try
        {
            string targetJson = _previousSnapshotsJson.Pop();
            var restoredData = JsonConvert.DeserializeObject<RunSaveData>(targetJson);
            if (restoredData == null || SaveDataManager.Instance == null || SceneLoader.Instance == null)
            {
                _previousSnapshotsJson.Push(targetJson);
                return false;
            }

            var state = Plugin.Instance.ApState;
            state.RemainingUndoCharges = Math.Max(0, state.RemainingUndoCharges - 1);
            state.Save();

            _currentSnapshotJson = targetJson;
            _isRestoringFromUndo = true;

            SaveDataManager.Instance.runSaveData = restoredData;
            SaveDataManager.Instance.StoreRunSaveData();

            Globals.ContinueRun = true;
            SceneLoader.Instance.LoadScene("ResetGameState", fadeOutMusic: true);
            return true;
        }
        catch (Exception ex)
        {
            _isRestoringFromUndo = false;
            Plugin.Logger.LogError($"Failed to perform Undo: {ex}");
            return false;
        }
    }
}
