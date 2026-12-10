using System.Linq;
using HarmonyLib;
using ShogunShowdown.Archipelago.Core;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class WarriorGamblePatches
{
    /// <summary>
    /// Guard WarriorGambleUpgrade.DifferentFromOriginalAttack when fewer than 2 distinct unlocked tiles exist
    /// so it can still re-roll the tile's upgrades without infinite-looping in PseudoRandomAttackEnumsGenerator.
    /// </summary>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(WarriorGambleUpgrade), "DifferentFromOriginalAttack")]
    private static bool DifferentFromOriginalAttackPrefix(WarriorGambleUpgrade __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || UnlocksManager.Instance == null)
        {
            return true;
        }

        var previousAttack = Traverse.Create(__instance).Field("previousAttack").GetValue<TileEnums.AttackEnum>();
        var unlocked = UnlocksManager.Instance.GetUnlockedTiles();
        if (!unlocked.Any(a => a != previousAttack))
        {
            __result = true;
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
