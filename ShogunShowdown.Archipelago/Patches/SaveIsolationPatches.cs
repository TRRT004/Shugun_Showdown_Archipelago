using HarmonyLib;
using ShogunShowdown.Archipelago.Core;
using UnityEngine.SceneManagement;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch(typeof(SaveDataManager))]
public static class SaveIsolationPatches
{
    public static bool IsApProfileActive { get; private set; }
    public static string ActiveSeed { get; private set; } = string.Empty;
    public static string ActiveSlot { get; private set; } = string.Empty;

    private static string PrefixName => $"AP_{ApSaveData.SanitizeFilePart(ActiveSeed)}_{ApSaveData.SanitizeFilePart(ActiveSlot)}_";

    [HarmonyPrefix]
    [HarmonyPatch("SaveDataFileName", MethodType.Getter)]
    private static bool GetSaveDataFileNamePrefix(ref string __result)
    {
        if (!IsApProfileActive) return true;
        __result = PrefixName + "SaveData.dat";
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch("RunSaveDataFileName", MethodType.Getter)]
    private static bool GetRunSaveDataFileNamePrefix(ref string __result)
    {
        if (!IsApProfileActive) return true;
        __result = PrefixName + "RunSaveData.dat";
        return false;
    }

    public static void ActivateApProfile(string seed, string slot)
    {
        ActiveSeed = seed;
        ActiveSlot = slot;
        IsApProfileActive = true;

        if (SaveDataManager.Instance != null)
        {
            SaveDataManager.Instance.LoadSaveData();
            SaveDataManager.Instance.LoadRunSaveData();
            Globals.ForcePlayTutorial = false;
            SkullMultiplierPatches.SuppressNext(() => Globals.KillCount = SaveDataManager.Instance.saveData.metaCurrency);
            Globals.NRuns = SaveDataManager.Instance.saveData.nRuns;

            if (UnlocksManager.Instance != null)
            {
                UnlocksManager.Instance.LoadFromSaveData(SaveDataManager.Instance.saveData);
            }
        }

        ReloadToTitleIfLoaded();
    }

    public static void DeactivateApProfile()
    {
        if (!IsApProfileActive) return;

        IsApProfileActive = false;
        ActiveSeed = string.Empty;
        ActiveSlot = string.Empty;

        if (SaveDataManager.Instance != null)
        {
            SaveDataManager.Instance.LoadSaveData();
            SaveDataManager.Instance.LoadRunSaveData();
            SkullMultiplierPatches.SuppressNext(() => Globals.KillCount = SaveDataManager.Instance.saveData.metaCurrency);
            Globals.NRuns = SaveDataManager.Instance.saveData.nRuns;

            if (UnlocksManager.Instance != null)
            {
                UnlocksManager.Instance.LoadFromSaveData(SaveDataManager.Instance.saveData);
            }
        }

        ReloadToTitleIfLoaded();
    }

    private static void ReloadToTitleIfLoaded()
    {
        var activeScene = SceneManager.GetActiveScene().name;
        if (activeScene == "Combat" || activeScene == "TitleScreen")
        {
            SceneManager.LoadScene("TitleScreen");
        }
    }
}
