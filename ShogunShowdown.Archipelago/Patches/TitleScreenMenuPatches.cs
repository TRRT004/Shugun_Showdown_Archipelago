using System;
using HarmonyLib;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Patches;

public sealed class ArchipelagoMenuButtonTag : MonoBehaviour { }

[HarmonyPatch]
public static class TitleScreenMenuPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(TitleScreenManager), "Start")]
    private static void TitleScreenStartPostfix(TitleScreenManager __instance)
    {
        var menuPage = Traverse.Create(__instance).Field("titleScreenMenuPage").GetValue<MenuPage>();
        if (menuPage == null)
        {
            return;
        }

        if (menuPage.GetComponentInChildren<ArchipelagoMenuButtonTag>(true) != null)
        {
            return;
        }

        var optionsItem = menuPage.GetComponentInChildren<OpenOptionsMenuItem>(true);
        if (optionsItem == null)
        {
            Plugin.Logger.LogWarning("Could not find OpenOptionsMenuItem on TitleScreen to clone for Archipelago menu.");
            return;
        }

        var clone = UnityEngine.Object.Instantiate(optionsItem.gameObject, optionsItem.transform.parent);
        clone.name = "ArchipelagoMenuItem";
        clone.transform.SetSiblingIndex(optionsItem.transform.GetSiblingIndex());
        clone.AddComponent<ArchipelagoMenuButtonTag>();

        foreach (var behaviour in clone.GetComponentsInChildren<Behaviour>(true))
        {
            if (behaviour != null && behaviour.GetType().Name == "LocalizeStringEvent")
            {
                behaviour.enabled = false;
            }
        }

        string label = Plugin.Instance.Client.IsConnected ? "Archipelago (Connected)" : "Archipelago";
        foreach (var comp in clone.GetComponentsInChildren<Component>(true))
        {
            if (comp == null) continue;
            string typeName = comp.GetType().Name;
            if (typeName == "TextMeshProUGUI" || typeName == "TMP_Text")
            {
                comp.GetType().GetProperty("text")?.SetValue(comp, label);
            }
        }

        if (menuPage.gameObject.activeSelf)
        {
            menuPage.InitializeNavigation();
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(OpenOptionsMenuItem), nameof(OpenOptionsMenuItem.OnSubmit))]
    private static bool OpenOptionsOnSubmitPrefix(OpenOptionsMenuItem __instance)
    {
        if (__instance.GetComponent<ArchipelagoMenuButtonTag>() == null)
        {
            return true;
        }

        Traverse.Create(__instance).Method("InteractionEffect").GetValue();

        var pageToDisable = Traverse.Create(__instance).Field("pageToDisableOnSubmit").GetValue<MenuPage>();
        if (pageToDisable != null)
        {
            pageToDisable.Disable();
        }

        var titleScreen = TitleScreenManager.Instance;
        if (titleScreen != null)
        {
            var titleObj = Traverse.Create(titleScreen).Field("title").GetValue<GameObject>();
            if (titleObj != null)
            {
                titleObj.SetActive(false);
            }
        }

        Plugin.Instance.ConnectionUI.OpenFromTitleMenu(titleScreen, pageToDisable);
        return false;
    }
}
