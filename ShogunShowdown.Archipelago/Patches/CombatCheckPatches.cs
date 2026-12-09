using System.Linq;
using HarmonyLib;
using ShogunShowdown.Archipelago.Core;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class CombatCheckPatches
{
    /// <summary>
    /// Guard WarriorGambleUpgrade.CanUpgradeTile when fewer than 2 distinct unlocked tiles exist (rules.py TODO).
    /// </summary>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(WarriorGambleUpgrade), nameof(WarriorGambleUpgrade.CanUpgradeTile))]
    private static bool WarriorGambleCanUpgradePrefix(Tile tile, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || UnlocksManager.Instance == null || tile == null)
        {
            return true;
        }

        var unlocked = UnlocksManager.Instance.GetUnlockedTiles();
        bool hasAlternative = unlocked.Any(a => a != tile.Attack.AttackEnum);
        if (!hasAlternative)
        {
            __result = false;
            return false;
        }

        return true;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(WarriorGambleUpgrade), nameof(WarriorGambleUpgrade.Upgrade))]
    private static void WarriorGambleUpgradePostfix()
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;
        Plugin.Instance.Client.SendLocationChecks(ApIds.FirstWarriorGambleLocationId);
    }
}
