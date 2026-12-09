using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using ShogunShowdown.Archipelago.Core;
using ShopStuff;
using UnityEngine;
using Utils;

namespace ShogunShowdown.Archipelago.Patches;

[HarmonyPatch]
public static class ShopPatches
{
    private static bool TryGetShopUpgradeLocationId(Shop? shop, ShopUpgradeShopItem upgradeItem, out long locId)
    {
        locId = 0;
        if (shop == null) return false;

        var shopData = Traverse.Create(shop).Field("shopData").GetValue<ShopData>();
        var shopId = ApIds.ResolveShopId(shopData?.technicalName);
        if (shopId == null) return false;

        if (!ApIds.ShopSlotToLocationIds.TryGetValue((shopId.Value, upgradeItem.shopItemTypeToIncrease), out var ids))
        {
            return false;
        }

        var purchased = Plugin.Instance.ApState.PurchasedShopUpgradeChecks;
        foreach (long candidate in ids)
        {
            if (!purchased.Contains(candidate))
            {
                locId = candidate;
                return true;
            }
        }
        return false;
    }

    // --- Camp Meta-Shop CanBeSold ---
    [HarmonyPrefix]
    [HarmonyPatch(typeof(UnlockTileShopItem), nameof(UnlockTileShopItem.CanBeSold), MethodType.Getter)]
    private static bool UnlockTileCanBeSoldPrefix(UnlockTileShopItem __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        if (ApIds.MetaShopUnlockIdToLocationId.TryGetValue(__instance.unlockId, out long locId))
        {
            __result = !Plugin.Instance.ApState.PurchasedMetaShopChecks.Contains(locId);
            return false;
        }
        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(UnlockSkillShopItem), nameof(UnlockSkillShopItem.CanBeSold), MethodType.Getter)]
    private static bool UnlockSkillCanBeSoldPrefix(UnlockSkillShopItem __instance, ref bool __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return true;
        if (ApIds.MetaShopUnlockIdToLocationId.TryGetValue(__instance.unlockId, out long locId))
        {
            __result = !Plugin.Instance.ApState.PurchasedMetaShopChecks.Contains(locId);
            return false;
        }
        return true;
    }

    // --- ShopItemUI Visuals & Text Override ---
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ShopItemUI), "InitializeItemGraphics")]
    private static void ShopItemInitializeGraphicsPostfix(ShopItemUI __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;

        long? locId = null;
        if (__instance.shopItemData is UnlockShopItemData unlockData &&
            ApIds.MetaShopUnlockIdToLocationId.TryGetValue(unlockData.unlockId, out long metaId))
        {
            locId = metaId;
        }
        else if (__instance.shopItemData is ShopUpgradeShopItem upgradeItem &&
                 Plugin.Instance.Client.ActiveSlotData.RandomizeShopUpgrades)
        {
            var shop = Traverse.Create(__instance).Field("shop").GetValue<Shop>();
            if (TryGetShopUpgradeLocationId(shop, upgradeItem, out long upgId))
            {
                locId = upgId;
            }
        }

        if (locId.HasValue && Plugin.Instance.ShopScoutCache.TryGetDisplay(locId.Value, out var display))
        {
            // Hide vanilla instantiated Tile preview on UnlockTileShopItem so it doesn't overlap our AP icon
            if (__instance.shopItemData is UnlockTileShopItem)
            {
                foreach (var tile in __instance.GetComponentsInChildren<Tile>(true))
                {
                    tile.gameObject.SetActive(false);
                }
            }
            if (__instance.itemSpriteRend != null && display.Sprite != null)
            {
                __instance.itemSpriteRend.sprite = display.Sprite;
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ShopItemUI), "InitializeInfoBoxText")]
    private static void ShopItemInitializeInfoBoxPostfix(ShopItemUI __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;

        long? locId = null;
        if (__instance.shopItemData is UnlockShopItemData unlockData &&
            ApIds.MetaShopUnlockIdToLocationId.TryGetValue(unlockData.unlockId, out long metaId))
        {
            locId = metaId;
        }
        else if (__instance.shopItemData is ShopUpgradeShopItem upgradeItem &&
                 Plugin.Instance.Client.ActiveSlotData.RandomizeShopUpgrades)
        {
            var shop = Traverse.Create(__instance).Field("shop").GetValue<Shop>();
            if (TryGetShopUpgradeLocationId(shop, upgradeItem, out long upgId))
            {
                locId = upgId;
            }
        }

        if (locId.HasValue && Plugin.Instance.ShopScoutCache.TryGetDisplay(locId.Value, out var display))
        {
            string info = TextUitls.SingleLineHeader(display.ColoredName)
                + "[vspace]\n<color=#" + __instance.shopItemData.itemTypeColorHex + ">Archipelago Check[end_color]\n"
                + display.Description;
            Traverse.Create(__instance).Property("InfoBoxText").SetValue(TextUitls.ReplaceTags(info));
        }
    }

    // --- Purchase Reporting ---
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ShopItemUI), "Buy")]
    private static void ShopItemBuyPrefix(ShopItemUI __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;

        if (__instance.shopItemData is UnlockShopItemData unlockData &&
            ApIds.MetaShopUnlockIdToLocationId.TryGetValue(unlockData.unlockId, out long metaId))
        {
            Plugin.Instance.ApState.PurchasedMetaShopChecks.Add(metaId);
            Plugin.Instance.ApState.Save();
            Plugin.Instance.Client.SendLocationChecks(metaId);
        }
    }

    // --- In-Game Shop Slot Gating (when RandomizeShopUpgrades == true) ---
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Shop), nameof(Shop.LoadFromSaveData))]
    private static void ShopLoadFromSaveDataPostfix(Shop __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RandomizeShopUpgrades)
        {
            return;
        }

        var shopData = Traverse.Create(__instance).Field("shopData").GetValue<ShopData>();
        var shopSaveData = Traverse.Create(__instance).Field("shopSaveData").GetValue<ShopSaveData>();
        var shopId = ApIds.ResolveShopId(shopData?.technicalName);
        if (shopData == null || shopSaveData == null || shopId == null)
        {
            return;
        }

        Plugin.Instance.ApState.UnlockedShopSlots.TryGetValue(shopId.Value, out var unlocked);
        for (int i = 0; i < shopSaveData.shopItemTypes.Length; i++)
        {
            var type = shopSaveData.shopItemTypes[i];
            var pool = Array.Find(shopData.pools, p => p.type == type);
            if (pool == null) continue;

            int extra = unlocked != null && unlocked.TryGetValue(type, out int val) ? val : 0;
            shopSaveData.nSlotsPerType[i] = Mathf.Clamp(pool.nSlotsInitial + extra, 0, pool.nSlotsMax);
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Shop), "GetPossibleShopUpgrades")]
    private static bool GetPossibleShopUpgradesPrefix(Shop __instance, ref List<ShopItemData> __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RandomizeShopUpgrades)
        {
            return true;
        }

        var list = new List<ShopItemData>();
        var upgradePool = Traverse.Create(__instance).Method("GetShopItemPoolOfType", ShopItemTypeEnum.shopUpgrade).GetValue<ShopItemPool>();
        if (upgradePool?.items != null)
        {
            foreach (var item in upgradePool.items)
            {
                if (item is ShopUpgradeShopItem upgradeItem && TryGetShopUpgradeLocationId(__instance, upgradeItem, out _))
                {
                    list.Add(item);
                }
            }
        }
        __result = list;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Shop), "UpgradeShopSequence")]
    private static bool UpgradeShopSequencePrefix(Shop __instance, ShopItemUI upgradeShopItemUI, ref IEnumerator __result)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RandomizeShopUpgrades)
        {
            return true;
        }

        __result = ApUpgradeShopSequence(__instance, upgradeShopItemUI);
        return false;
    }

    private static IEnumerator ApUpgradeShopSequence(Shop shop, ShopItemUI upgradeShopItemUI)
    {
        if (upgradeShopItemUI.shopItemData is ShopUpgradeShopItem upgradeItem &&
            TryGetShopUpgradeLocationId(shop, upgradeItem, out long locId))
        {
            Plugin.Instance.ApState.PurchasedShopUpgradeChecks.Add(locId);
            Plugin.Instance.ApState.Save();
            Plugin.Instance.Client.SendLocationChecks(locId);
        }

        Vector3 bannerPos = Camera.main != null
            ? new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0f)
            : Vector3.zero;
        var bannerGo = EffectsManager.Instance.CreateInGameEffect("UnlockBanner", bannerPos);
        var unlockBanner = bannerGo.GetComponent<UnlockBanner>();
        string label = upgradeShopItemUI.shopItemData.Name;
        unlockBanner.Initialize(string.Format(LocalizationUtils.LocalizedString("Terms", "Unlocked"), label), "ShopUpgrade");

        while (unlockBanner != null)
        {
            yield return null;
        }
        while (upgradeShopItemUI != null)
        {
            yield return null;
        }

        Traverse.Create(shop).Method("ItemBoughtSequenceOver").GetValue();
        Traverse.Create(shop).Field("shopAlreadyUpgraded").SetValue(true);
        EventsManager.Instance.SaveRunProgress.Invoke();
    }
}
