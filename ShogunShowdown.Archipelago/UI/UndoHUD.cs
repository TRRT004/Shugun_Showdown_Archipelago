using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Gameplay;
using ShogunShowdown.Archipelago.Patches;
using UnityEngine;

namespace ShogunShowdown.Archipelago.UI;

public sealed class UndoHUD
{
    private readonly PluginConfig _config;
    private readonly UndoManager _undo;

    public UndoHUD(PluginConfig config, UndoManager undo)
    {
        _config = config;
        _undo = undo;
    }

    public void OnGUI()
    {
        if (!SaveIsolationPatches.IsApProfileActive || !_config.ShowUndoHud.Value)
        {
            return;
        }
        if (_undo.MaxCharges <= 0 || Globals.InCamp || Globals.Tutorial)
        {
            return;
        }
        if (CombatSceneManager.Instance == null || !(CombatSceneManager.Instance.Room is CombatRoom))
        {
            return;
        }

        int remaining = _undo.RemainingCharges;
        int max = _undo.MaxCharges;
        bool canUndo = _undo.CanUndoNow;

        float width = 165f;
        float height = 34f;
        float x = Screen.width - width - 16f;
        float y = Screen.height - height - 16f;

        bool prevEnabled = GUI.enabled;
        GUI.enabled = canUndo;
        string label = $"Undo ({remaining}/{max}) [{_config.UndoKey.Value}]";
        if (GUI.Button(new Rect(x, y, width, height), label) && canUndo)
        {
            _undo.TryPerformUndo();
        }
        GUI.enabled = prevEnabled;
    }
}
