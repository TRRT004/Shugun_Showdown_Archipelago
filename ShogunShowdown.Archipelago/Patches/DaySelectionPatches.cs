using System;
using HarmonyLib;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class DaySelectionPatches
{
    private static int MaxUnlockedDay =>
        Plugin.Instance.ApState.GetMaxUnlockedDay(Plugin.Instance.Client.ActiveSlotData.ProgressiveDays);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(HeroSelection), "DaySelectionActive", MethodType.Getter)]
    private static bool DaySelectionActivePrefix(ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.ProgressiveDays)
        {
            return true;
        }

        __result = Globals.Hero != null && Globals.Hero.Unlocked && MaxUnlockedDay > 1;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(DaySelection), nameof(DaySelection.SetInitiallySelectedDayForHero))]
    private static bool SetInitialDayPrefix(DaySelection __instance, Hero hero)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.ProgressiveDays)
        {
            return true;
        }

        int targetDay = Mathf.Clamp(hero.CharacterSaveData.bestDay + 1, 1, MaxUnlockedDay);
        __instance.UpdateDay(targetDay);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(DaySelection), nameof(DaySelection.UpdateDay))]
    private static void UpdateDayPrefix(ref int day)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.ProgressiveDays)
        {
            return;
        }

        day = Mathf.Clamp(day, 1, MaxUnlockedDay);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(DaySelection), nameof(DaySelection.UpdateDay))]
    private static void UpdateDayPostfix(DaySelection __instance, int day)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.ProgressiveDays)
        {
            return;
        }

        var nextButton = Traverse.Create(__instance).Field("nextButton").GetValue<MyButton>();
        if (nextButton != null)
        {
            nextButton.Interactable = day < MaxUnlockedDay;
        }
    }
}
