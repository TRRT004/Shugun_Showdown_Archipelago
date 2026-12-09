using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Parameters;
using TileEnums;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class HeroAndDeckPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(Hero), nameof(Hero.Unlocked), MethodType.Getter)]
    private static bool HeroUnlockedPrefix(Hero __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        __result = Plugin.Instance.ApState.HasAnyUnlockedDeck(__instance.HeroEnum);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Hero), nameof(Hero.IsDeckUnlocked))]
    private static bool IsDeckUnlockedPrefix(Hero __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        __result = Plugin.Instance.ApState.IsDeckUnlocked(__instance.HeroEnum, __instance.DeckIndex);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Hero), nameof(Hero.AltDeckUnlocked), MethodType.Getter)]
    private static bool AltDeckUnlockedPrefix(Hero __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        __result = Plugin.Instance.ApState.IsDeckUnlocked(__instance.HeroEnum, StartingDeckSelection.iAltDeck);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Hero), nameof(Hero.RandomDeckUnlocked), MethodType.Getter)]
    private static bool RandomDeckUnlockedPrefix(Hero __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        __result = Plugin.Instance.ApState.IsDeckUnlocked(__instance.HeroEnum, StartingDeckSelection.iRandomDeck);
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Hero), nameof(Hero.Start))]
    private static void HeroStartPostfix(Hero __instance)
    {
        ApplyAbilityAndDeckState(__instance);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(HeroSelection), nameof(HeroSelection.InitializeForNewHero))]
    private static void InitializeForNewHeroPostfix(Hero hero)
    {
        ApplyAbilityAndDeckState(hero);
    }

    private static void ApplyAbilityAndDeckState(Hero hero)
    {
        if (!SaveIsolationPatches.IsApProfileActive || hero == null) return;

        if (hero.SpecialMove != null)
        {
            hero.SpecialMove.IsEnabled = Plugin.Instance.ApState.UnlockedHeroAbilities.Contains(hero.HeroEnum);
        }

        if (!Plugin.Instance.ApState.IsDeckUnlocked(hero.HeroEnum, hero.DeckIndex) &&
            Plugin.Instance.ApState.HasAnyUnlockedDeck(hero.HeroEnum))
        {
            hero.DeckIndex = Plugin.Instance.ApState.GetFirstUnlockedDeck(hero.HeroEnum);
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(StartingDeckSelection), nameof(StartingDeckSelection.CanBeNavigatedTo), MethodType.Getter)]
    private static bool StartingDeckCanBeNavigatedToPrefix(ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        __result = Globals.Hero != null && Plugin.Instance.ApState.HasAnyUnlockedDeck(Globals.Hero.HeroEnum);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(StartingDeckSelection), nameof(StartingDeckSelection.Open))]
    private static bool StartingDeckOpenPrefix(StartingDeckSelection __instance, Hero hero)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;

        if (!Plugin.Instance.ApState.HasAnyUnlockedDeck(hero.HeroEnum))
        {
            __instance.gameObject.SetActive(false);
            return false;
        }

        if (!Plugin.Instance.ApState.IsDeckUnlocked(hero.HeroEnum, hero.DeckIndex))
        {
            hero.DeckIndex = Plugin.Instance.ApState.GetFirstUnlockedDeck(hero.HeroEnum);
        }

        __instance.gameObject.SetActive(true);
        __instance.transform.SetParent(TilesManager.Instance.hand.transform);
        __instance.transform.localPosition = UnityEngine.Vector3.zero;
        __instance.UpdateStateForHero(hero);

        bool showReroll = hero.DeckIndex == StartingDeckSelection.iRandomDeck && hero.IsDeckUnlocked();
        Traverse.Create(__instance).Method("RerollDeckUISetVisible", showReroll).GetValue();
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(StartingDeckSelection), nameof(StartingDeckSelection.Close))]
    private static bool StartingDeckClosePrefix(StartingDeckSelection __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;

        var hero = Traverse.Create(__instance).Field("hero").GetValue<Hero>();
        if (hero != null && !hero.IsDeckUnlocked())
        {
            hero.DeckIndex = Plugin.Instance.ApState.GetFirstUnlockedDeck(hero.HeroEnum);
            Traverse.Create(__instance).Method("UpdateDeck").GetValue();
        }

        Traverse.Create(__instance).Method("RerollDeckUISetVisible", false).GetValue();
        __instance.gameObject.SetActive(false);
        var heroSelection = Traverse.Create(__instance).Field("heroSelection").GetValue<HeroSelection>();
        if (heroSelection != null)
        {
            __instance.transform.SetParent(heroSelection.transform);
        }
        if (Globals.Hero != null)
        {
            Globals.Hero.AllowTurnAround = true;
        }
        return false;
    }

    /// <summary>
    /// Guard against crashes in vanilla PickTilesForRandomDeck() when fewer than 2 tiles are unlocked
    /// or none of the unlocked tiles are in GameParams.randomStartingDeckShortlist (rules.py TODO).
    /// </summary>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(StartingDeckSelection), "PickTilesForRandomDeck")]
    private static bool PickTilesForRandomDeckPrefix(ref List<AttackEnum> __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || UnlocksManager.Instance == null)
        {
            return true;
        }

        List<AttackEnum> unlocked = UnlocksManager.Instance.GetUnlockedTiles();
        List<AttackEnum> shortlist = GameParams.randomStartingDeckShortlist
            .Where(t => unlocked.Contains(t))
            .ToList();

        AttackEnum first;
        if (shortlist.Count > 0)
        {
            first = shortlist[UnityEngine.Random.Range(0, shortlist.Count)];
        }
        else if (unlocked.Count > 0)
        {
            first = unlocked[UnityEngine.Random.Range(0, unlocked.Count)];
        }
        else
        {
            first = GameParams.randomStartingDeckShortlist[UnityEngine.Random.Range(0, GameParams.randomStartingDeckShortlist.Length)];
        }

        unlocked.Remove(first);
        AttackEnum second = unlocked.Count > 0
            ? unlocked[UnityEngine.Random.Range(0, unlocked.Count)]
            : first;

        __result = new List<AttackEnum> { first, second };
        return false;
    }
}
