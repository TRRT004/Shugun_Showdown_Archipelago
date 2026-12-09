using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Gameplay;
using ShogunShowdown.Archipelago.Patches;
using UnityEngine;

namespace ShogunShowdown.Archipelago.UI;

public sealed class DeliveryQueueHUD
{
    private readonly PluginConfig _config;
    private readonly DeferredDeliveryManager _delivery;
    private GUIStyle? _labelStyle;

    public DeliveryQueueHUD(PluginConfig config, DeferredDeliveryManager delivery)
    {
        _config = config;
        _delivery = delivery;
    }

    public void OnGUI()
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return;
        }

        var state = Plugin.Instance.ApState;
        int trapCount = state.PendingRunTraps.Count;
        int fillerCount = state.PendingRunFillers.Count;
        if (trapCount == 0 && fillerCount == 0)
        {
            return;
        }

        bool inCombat = CombatSceneManager.Instance != null && CombatSceneManager.Instance.Room is CombatRoom;
        if (!inCombat && !_config.ShowQueueHudInCamp.Value)
        {
            return;
        }

        _labelStyle ??= new GUIStyle(GUI.skin.label)
        {
            richText = true,
            wordWrap = false,
            fontSize = 13
        };

        float width = 285f;
        float lines = (trapCount > 0 ? 1 : 0) + (fillerCount > 0 ? 1 : 0);
        float height = 34f + (lines * 24f);
        float x = Screen.width - width - 16f;
        float y = 16f;

        GUI.Box(new Rect(x, y, width, height), "AP Delivery Queue");
        GUILayout.BeginArea(new Rect(x + 8f, y + 24f, width - 16f, height - 28f));

        if (trapCount > 0)
        {
            string trapName = DeferredDeliveryManager.GetItemDisplayName(state.PendingRunTraps[0]);
            string turnText = inCombat ? $"in {_delivery.TurnsUntilNextTrap}t" : "in combat";
            GUILayout.Label($"<color=#FA8072>Trap ({trapCount}):</color> {trapName} <color=#FFD166>({turnText})</color>", _labelStyle);
        }

        if (fillerCount > 0)
        {
            string fillerName = DeferredDeliveryManager.GetItemDisplayName(state.PendingRunFillers[0]);
            string turnText = inCombat ? $"in {_delivery.TurnsUntilNextFiller}t" : "in combat";
            GUILayout.Label($"<color=#00EEEE>Reward ({fillerCount}):</color> {fillerName} <color=#FFD166>({turnText})</color>", _labelStyle);
        }

        GUILayout.EndArea();
    }
}
