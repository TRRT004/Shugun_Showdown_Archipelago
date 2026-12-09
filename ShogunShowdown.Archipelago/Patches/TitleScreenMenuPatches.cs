using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Patches;

public sealed class ArchipelagoMenuButtonTag : MonoBehaviour { }

[HarmonyPatch]
public static class TitleScreenMenuPatches
{
    private static string ButtonLabel =>
        Plugin.Instance.Client.IsConnected ? "Archipelago (Connected)" : "Archipelago";

    [HarmonyPostfix]
    [HarmonyPatch(typeof(TitleScreenManager), "Start")]
    private static void TitleScreenStartPostfix(TitleScreenManager __instance)
    {
        var menuPage = Traverse.Create(__instance).Field("titleScreenMenuPage").GetValue<MenuPage>();
        if (menuPage != null)
        {
            TryInjectArchipelagoButton(menuPage);
        }
        else
        {
            Plugin.Logger.LogWarning("TitleScreenManager.titleScreenMenuPage was null in Start.");
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(MenuPage), nameof(MenuPage.Enable))]
    private static void MenuPageEnablePostfix(MenuPage __instance)
    {
        if (TitleScreenManager.Instance == null)
        {
            return;
        }

        var titlePage = Traverse.Create(TitleScreenManager.Instance).Field("titleScreenMenuPage").GetValue<MenuPage>();
        if (__instance == titlePage)
        {
            TryInjectArchipelagoButton(__instance);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(OptionsMenuItem), "OnEnable")]
    private static void OptionsMenuItemOnEnablePostfix(OptionsMenuItem __instance)
    {
        if (__instance.GetComponent<ArchipelagoMenuButtonTag>() != null)
        {
            ApplyButtonLabel(__instance.gameObject);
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

    private static void TryInjectArchipelagoButton(MenuPage menuPage)
    {
        Transform container = menuPage.transform.Find("Canvas/MenuItems") ?? menuPage.transform;

        var existing = container.GetComponentInChildren<ArchipelagoMenuButtonTag>(true);
        if (existing != null)
        {
            existing.gameObject.SetActive(true);
            ApplyButtonLabel(existing.gameObject);
            if (menuPage.gameObject.activeSelf)
            {
                menuPage.InitializeNavigation();
            }
            return;
        }

        OptionsMenuItem? targetItem = container.GetComponentInChildren<OpenOptionsMenuItem>(true);
        if (targetItem == null)
        {
            targetItem = container.GetComponentInChildren<OptionsMenuItem>(true);
            Plugin.Logger.LogWarning($"OpenOptionsMenuItem not found under '{container.name}'. Fallback item: {(targetItem != null ? targetItem.GetType().Name : "none")}");
            if (targetItem == null)
            {
                return;
            }
        }

        var parent = targetItem.transform.parent;
        var clone = UnityEngine.Object.Instantiate(targetItem.gameObject, parent);
        clone.name = "ArchipelagoMenuItem";
        clone.SetActive(true);
        clone.transform.SetSiblingIndex(targetItem.transform.GetSiblingIndex());
        clone.AddComponent<ArchipelagoMenuButtonTag>();

        foreach (var behaviour in clone.GetComponentsInChildren<Behaviour>(true))
        {
            if (behaviour != null && behaviour.GetType().Name.Contains("Localize"))
            {
                behaviour.enabled = false;
            }
        }

        ApplyButtonLabel(clone);
        EnsureLayoutOrSpacing(parent, clone.transform, targetItem.transform);

        if (menuPage.gameObject.activeSelf)
        {
            menuPage.InitializeNavigation();
        }

        Plugin.Logger.LogInfo(
            $"Injected Archipelago button into TitleScreen menu (parent={parent.name}, active={clone.activeInHierarchy}, siblingIndex={clone.transform.GetSiblingIndex()})."
        );
    }

    private static void ApplyButtonLabel(GameObject buttonRoot)
    {
        string label = ButtonLabel;
        foreach (var comp in buttonRoot.GetComponentsInChildren<Component>(true))
        {
            if (comp == null) continue;
            string typeName = comp.GetType().Name;
            if (typeName == "TextMeshProUGUI" || typeName == "TMP_Text")
            {
                comp.GetType().GetProperty("text")?.SetValue(comp, label);
            }
        }
    }

    private static void EnsureLayoutOrSpacing(Transform parent, Transform cloneTransform, Transform templateTransform)
    {
        Component? layoutGroup = null;
        foreach (var comp in parent.GetComponents<Component>())
        {
            if (comp != null && comp.GetType().Name.Contains("LayoutGroup"))
            {
                layoutGroup = comp;
                break;
            }
        }

        if (layoutGroup != null)
        {
            Canvas.ForceUpdateCanvases();
            var rebuilderType = Type.GetType("UnityEngine.UI.LayoutRebuilder, UnityEngine.UI");
            var forceRebuild = rebuilderType?.GetMethod("ForceRebuildLayoutImmediate", BindingFlags.Public | BindingFlags.Static);
            if (parent is RectTransform rt && forceRebuild != null)
            {
                forceRebuild.Invoke(null, new object[] { rt });
            }
            return;
        }

        // Fallback if parent does not use a LayoutGroup: place above template and shift subsequent siblings down
        float stepY = 42f;
        if (parent.childCount >= 3)
        {
            float y0 = parent.GetChild(0).localPosition.y;
            float y1 = parent.GetChild(1).localPosition.y;
            if (Mathf.Abs(y0 - y1) > 1f)
            {
                stepY = Mathf.Abs(y0 - y1);
            }
        }

        int insertIdx = cloneTransform.GetSiblingIndex();
        cloneTransform.localPosition = templateTransform.localPosition;
        for (int i = insertIdx + 1; i < parent.childCount; i++)
        {
            var child = parent.GetChild(i);
            var pos = child.localPosition;
            pos.y -= stepY;
            child.localPosition = pos;
        }
    }
}
