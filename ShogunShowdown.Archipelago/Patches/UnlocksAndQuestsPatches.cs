using HarmonyLib;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Gameplay;
using UnlocksID;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class UnlocksAndQuestsPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(UnlocksManager), nameof(UnlocksManager.Unlock))]
    private static bool UnlockPrefix(UnlockID id)
    {
        if (!SaveIsolationPatches.IsApProfileActive || ItemReceiver.BypassUnlockGate)
        {
            return true;
        }

        var client = Plugin.Instance.Client;
        var slotData = client.ActiveSlotData;

        // Report Progression milestones (1000..1400)
        if (ApIds.ProgressionUnlockIds.Contains(id))
        {
            client.SendLocationChecks((long)id);
            return true;
        }

        // Report Achievements (1015..1207) if enabled
        if (ApIds.AchievementUnlockIds.Contains(id))
        {
            if (slotData.IncludeAchievements)
            {
                client.SendLocationChecks((long)id);
            }
            return true;
        }

        // Block vanilla local unlocks for randomized Tiles, Skills, and Heroes
        UnlockType type = ID.GetUnlockType(id);
        if (type == UnlockType.tile || type == UnlockType.skill || type == UnlockType.hero)
        {
            return false;
        }

        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MapConnection), nameof(MapConnection.IsWalkable), MethodType.Getter)]
    private static bool MapConnectionIsWalkablePrefix(MapConnection __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return true;
        }

        bool forceDisabled = Traverse.Create(__instance).Field("forceDisabled").GetValue<bool>();
        __result = !forceDisabled;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Quest), nameof(Quest.SetSteamAchievementIfNotAlreadyObtained))]
    private static bool SetSteamAchievementPrefix()
    {
        if (!SaveIsolationPatches.IsApProfileActive)
        {
            return true;
        }
        return Plugin.Instance.PluginConfig.AllowSteamAchievements.Value;
    }
}
