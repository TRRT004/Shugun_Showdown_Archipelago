using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Patches;

public sealed class ArchipelagoMenuButtonTag : MonoBehaviour { }

public sealed class ApNativeRowTag : MonoBehaviour
{
    public string RowKey = string.Empty;
}

internal sealed class ApTitleLayoutAdjustedTag : MonoBehaviour { }

[HarmonyPatch]
public static class TitleScreenMenuPatches
{
    private static readonly string[] RowKeys =
    {
        "host",
        "port",
        "slot",
        "password",
        "status",
        "connect",
        "back"
    };

    private static string ButtonLabel =>
        Plugin.Instance.Client.IsConnected ? "<color=#00FF7F>Archipelago</color>" : "Archipelago";

    [HarmonyPostfix]
    [HarmonyPatch(typeof(TitleScreenManager), "Start")]
    private static void TitleScreenStartPostfix(TitleScreenManager __instance)
    {
        var menuPage = Traverse.Create(__instance).Field("titleScreenMenuPage").GetValue<MenuPage>();
        if (menuPage != null)
        {
            TryInjectArchipelagoButton(menuPage);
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
            SetAllTmpText(__instance.gameObject, ButtonLabel);
        }
        else if (__instance.GetComponent<ApNativeRowTag>() != null)
        {
            Plugin.Instance.ConnectionUI.RefreshAllRowLabels();
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(MenuUINavigationManager), "ShouldProcessInput", MethodType.Getter)]
    private static bool ShouldProcessMenuInputPrefix(ref bool __result)
    {
        if (Plugin.Instance != null && Plugin.Instance.ConnectionUI.IsEditing)
        {
            __result = false;
            return false;
        }
        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(OpenOptionsMenuItem), nameof(OpenOptionsMenuItem.OnSubmit))]
    private static bool OpenOptionsOnSubmitPrefix(OpenOptionsMenuItem __instance)
    {
        var rowTag = __instance.GetComponent<ApNativeRowTag>();
        if (rowTag != null)
        {
            Traverse.Create(__instance).Method("InteractionEffect").GetValue();
            Plugin.Instance.ConnectionUI.HandleNativeRowSubmit(rowTag.RowKey);
            return false;
        }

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

        var apPage = GetOrCreateArchipelagoMenuPage(titleScreen, pageToDisable, __instance, out var rowObjects);
        if (apPage != null)
        {
            Plugin.Instance.ConnectionUI.OpenNativeMenu(titleScreen, pageToDisable, apPage, rowObjects);
        }

        return false;
    }

    private static MenuPage? GetOrCreateArchipelagoMenuPage(
        TitleScreenManager? titleScreen,
        MenuPage? titleMenuPage,
        OpenOptionsMenuItem buttonTemplate,
        out Dictionary<string, GameObject> rowObjects)
    {
        rowObjects = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
        Transform? parentTransform = titleMenuPage != null
            ? titleMenuPage.transform.parent
            : titleScreen?.transform;

        if (parentTransform == null)
        {
            return null;
        }

        Transform? existingTransform = parentTransform.Find("ArchipelagoMenuPage");
        if (existingTransform != null)
        {
            var existingPage = existingTransform.GetComponent<MenuPage>();
            if (existingPage != null)
            {
                foreach (var tag in existingTransform.GetComponentsInChildren<ApNativeRowTag>(true))
                {
                    rowObjects[tag.RowKey] = tag.gameObject;
                }
                return existingPage;
            }
        }

        MenuPage? sourcePage = null;
        var optionsMenu = UnityEngine.Object.FindObjectOfType<OptionsMenu>(true);
        if (optionsMenu != null)
        {
            sourcePage = Traverse.Create(optionsMenu).Field("initialMenuPage").GetValue<MenuPage>();
        }
        sourcePage ??= titleMenuPage;
        if (sourcePage == null)
        {
            return null;
        }

        var pageGo = UnityEngine.Object.Instantiate(sourcePage.gameObject, parentTransform);
        pageGo.name = "ArchipelagoMenuPage";
        pageGo.transform.localScale = Vector3.one;
        pageGo.transform.localPosition = sourcePage.transform.localPosition;
        pageGo.SetActive(false);

        var apPage = pageGo.GetComponent<MenuPage>();
        var headerGo = Traverse.Create(apPage).Field("header").GetValue<GameObject>();
        if (headerGo != null)
        {
            DisableLocalizeComponents(headerGo);
            SetAllTmpText(headerGo, "ARCHIPELAGO");
        }

        Transform? itemsContainer = pageGo.transform.Find("Canvas/MenuItems") ?? pageGo.transform;
        for (int i = itemsContainer.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.DestroyImmediate(itemsContainer.GetChild(i).gameObject);
        }

        OptionsMenuItem? backItem = null;
        foreach (string key in RowKeys)
        {
            var rowGo = UnityEngine.Object.Instantiate(buttonTemplate.gameObject, itemsContainer);
            rowGo.name = $"ApRow_{key}";
            rowGo.SetActive(true);

            // Remove TitleScreen button tag if cloned from the injected button
            var oldBtnTag = rowGo.GetComponent<ArchipelagoMenuButtonTag>();
            if (oldBtnTag != null)
            {
                UnityEngine.Object.DestroyImmediate(oldBtnTag);
            }

            DisableLocalizeComponents(rowGo);
            var tag = rowGo.AddComponent<ApNativeRowTag>();
            tag.RowKey = key;
            rowObjects[key] = rowGo;

            if (key == "back")
            {
                backItem = rowGo.GetComponent<OptionsMenuItem>();
            }
        }

        if (backItem != null)
        {
            Traverse.Create(apPage).Field("backMenuItem").SetValue(backItem);
        }

        EnsureLayoutGroupRebuild(itemsContainer);
        return apPage;
    }

    private static void TryInjectArchipelagoButton(MenuPage menuPage)
    {
        Transform container = menuPage.transform.Find("Canvas/MenuItems") ?? menuPage.transform;

        var existing = container.GetComponentInChildren<ArchipelagoMenuButtonTag>(true);
        if (existing != null)
        {
            existing.gameObject.SetActive(true);
            SetAllTmpText(existing.gameObject, ButtonLabel);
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

        DisableLocalizeComponents(clone);
        SetAllTmpText(clone, ButtonLabel);
        EnsureLayoutOrSpacing(parent, clone.transform, targetItem.transform);
        FitTitleMenuOnScreen(parent);

        if (menuPage.gameObject.activeSelf)
        {
            menuPage.InitializeNavigation();
        }
    }

    private static void FitTitleMenuOnScreen(Transform parent)
    {
        if (parent.GetComponent<ApTitleLayoutAdjustedTag>() != null)
        {
            return;
        }

        int activeCount = 0;
        for (int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i).gameObject.activeSelf)
            {
                activeCount++;
            }
        }

        if (activeCount < 5)
        {
            return;
        }

        parent.gameObject.AddComponent<ApTitleLayoutAdjustedTag>();

        if (parent is RectTransform rt)
        {
            rt.anchoredPosition += new Vector2(0f, 22f);
        }
        else
        {
            parent.localPosition += new Vector3(0f, 22f, 0f);
        }

        EnsureLayoutGroupRebuild(parent);
    }

    internal static void DisableLocalizeComponents(GameObject root)
    {
        foreach (var behaviour in root.GetComponentsInChildren<Behaviour>(true))
        {
            if (behaviour != null && behaviour.GetType().Name.Contains("Localize"))
            {
                behaviour.enabled = false;
            }
        }
    }

    internal static void SetAllTmpText(GameObject root, string text)
    {
        foreach (var comp in root.GetComponentsInChildren<Component>(true))
        {
            if (comp == null) continue;
            string typeName = comp.GetType().Name;
            if (typeName == "TextMeshProUGUI" || typeName == "TMP_Text")
            {
                comp.GetType().GetProperty("text")?.SetValue(comp, text);
            }
        }
    }

    private static void EnsureLayoutGroupRebuild(Transform container)
    {
        Canvas.ForceUpdateCanvases();
        var rebuilderType = Type.GetType("UnityEngine.UI.LayoutRebuilder, UnityEngine.UI");
        var forceRebuild = rebuilderType?.GetMethod("ForceRebuildLayoutImmediate", BindingFlags.Public | BindingFlags.Static);
        if (container is RectTransform rt && forceRebuild != null)
        {
            forceRebuild.Invoke(null, new object[] { rt });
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
            EnsureLayoutGroupRebuild(parent);
            return;
        }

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
