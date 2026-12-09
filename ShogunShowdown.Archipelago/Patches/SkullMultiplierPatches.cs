using System;
using HarmonyLib;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class SkullMultiplierPatches
{
    private static int _suppressDepth;

    public static void SuppressNext(Action action)
    {
        _suppressDepth++;
        try
        {
            action();
        }
        finally
        {
            _suppressDepth--;
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Globals), nameof(Globals.KillCount), MethodType.Setter)]
    private static void KillCountSetterPrefix(ref int value)
    {
        if (!SaveIsolationPatches.IsApProfileActive || _suppressDepth > 0)
        {
            return;
        }

        int mult = Plugin.Instance.Client.ActiveSlotData.SkullMultiplier;
        if (mult <= 1)
        {
            return;
        }

        int current = Globals.KillCount;
        if (value > current)
        {
            int delta = value - current;
            value = current + (delta * mult);
        }
    }
}
