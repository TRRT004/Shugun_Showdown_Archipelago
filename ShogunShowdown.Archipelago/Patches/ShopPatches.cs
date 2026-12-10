using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using Parameters;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Gameplay;
using ShopStuff;
using TileEnums;
using UnityEngine;
using UnlocksID;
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
            ApplyScoutedItemGraphic(__instance, display);
            UpdateScoutedInfoBoxText(__instance, display);
        }
    }

    private static void ApplyScoutedItemGraphic(ShopItemUI itemUI, ScoutedDisplayInfo display)
    {
        // 1. Local Shogun Showdown Combat Tile -> native Tile prefab always takes priority
        if (display.IsShogunShowdownItem &&
            ApIds.TileItemIdToUnlockId.TryGetValue(display.ItemId, out UnlockID tileUnlock) &&
            ID.tilesID.TryGetValue(tileUnlock, out AttackEnum targetAttack))
        {
            if (itemUI.shopItemData is UnlockTileShopItem tileShop && tileShop.attackEnum == targetAttack)
            {
                return;
            }

            HideChildTiles(itemUI);
            if (itemUI.itemSpriteRend != null)
            {
                itemUI.itemSpriteRend.sprite = null;
            }

            if (TilesFactory.Instance != null)
            {
                var tile = TilesFactory.Instance.Create(targetAttack);
                tile.transform.SetParent(itemUI.transform);
                tile.transform.localPosition = Vector3.up * 7f * TechParams.pixelSize;
                tile.Interactable = false;
                if (tile.InfoBoxActivator != null)
                {
                    tile.InfoBoxActivator.ColliderEnabled = false;
                }
            }
            return;
        }

        // 2. Local Shogun Showdown Skill -> native Skill sprite always takes priority
        if (display.IsShogunShowdownItem &&
            ApIds.SkillItemIdToUnlockId.TryGetValue(display.ItemId, out UnlockID skillUnlock) &&
            ID.skillsID.TryGetValue(skillUnlock, out Type skillType))
        {
            if (itemUI.shopItemData is UnlockSkillShopItem skillShop && skillShop.unlockId == skillUnlock)
            {
                return;
            }

            HideChildTiles(itemUI);
            Sprite? nativeSkillSprite = FindLoadedSkillSprite(skillType);
            if (itemUI.itemSpriteRend != null)
            {
                itemUI.itemSpriteRend.sprite = nativeSkillSprite ?? display.CustomSprite ?? display.FallbackApSprite;
            }
            return;
        }

        // 3. External APWorld items & AP-only items -> custom PNG sprite or default Archipelago logo
        HideChildTiles(itemUI);
        if (itemUI.itemSpriteRend != null)
        {
            itemUI.itemSpriteRend.sprite = display.CustomSprite ?? display.FallbackApSprite;
        }
    }

    private static void HideChildTiles(ShopItemUI itemUI)
    {
        foreach (var tile in itemUI.GetComponentsInChildren<Tile>(true))
        {
            tile.gameObject.SetActive(false);
        }
    }

    private static Sprite? FindLoadedSkillSprite(Type skillType)
    {
        foreach (var skill in Resources.FindObjectsOfTypeAll<Skill>())
        {
            if (skill != null && skill.GetType() == skillType && skill.Sprite != null)
            {
                return skill.Sprite;
            }
        }
        return null;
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
            UpdateScoutedInfoBoxText(__instance, display);
        }
    }

    private static void UpdateScoutedInfoBoxText(ShopItemUI itemUI, ScoutedDisplayInfo display)
    {
        string? nativeDesc = TryGetNativeDescription(itemUI, display);
        string subheader = display.IsLocalPlayer && display.IsShogunShowdownItem
            ? GetLocalItemTypeLabel(display.ItemId)
            : "Archipelago Check";

        string info = TextUitls.SingleLineHeader(display.ColoredName)
            + "[vspace]\n<color=#" + itemUI.shopItemData.itemTypeColorHex + ">" + subheader + "[end_color]";
        if (!string.IsNullOrEmpty(nativeDesc))
        {
            info += "\n" + nativeDesc;
        }
        else if (display.IsLocalPlayer && display.IsShogunShowdownItem && ApIds.TileItemIdToUnlockId.ContainsKey(display.ItemId))
        {
            info += "\nOnce unlocked, you may find this tile in future runs.";
        }

        if (!display.IsLocalPlayer)
        {
            info += "\n" + display.Description;
        }

        Traverse.Create(itemUI).Property("InfoBoxText").SetValue(TextUitls.ReplaceTags(info));
    }

    private static string GetLocalItemTypeLabel(long itemId)
    {
        if (ApIds.TileItemIdToUnlockId.ContainsKey(itemId)) return "Unlock Tile";
        if (ApIds.SkillItemIdToUnlockId.ContainsKey(itemId)) return "Unlock Skill";
        if (ApIds.HeroDeckItemIdToHeroAndDeck.ContainsKey(itemId)) return "Unlock Hero";
        if (ApIds.HeroAbilityItemIdToHero.ContainsKey(itemId)) return "Unlock Ability";
        if (ApIds.ShopUpgradeItemIdToSlot.ContainsKey(itemId)) return "Shop Upgrade";
        return "Archipelago Item";
    }

    private static string? TryGetNativeDescription(ShopItemUI itemUI, ScoutedDisplayInfo display)
    {
        if (!display.IsShogunShowdownItem)
        {
            return null;
        }

        if (ApIds.TileItemIdToUnlockId.TryGetValue(display.ItemId, out UnlockID tileUnlock) &&
            ID.tilesID.TryGetValue(tileUnlock, out AttackEnum targetAttack))
        {
            foreach (var tile in itemUI.GetComponentsInChildren<Tile>(true))
            {
                if (tile != null && tile.gameObject.activeSelf && tile.Attack != null && tile.Attack.AttackEnum == targetAttack)
                {
                    return tile.Attack.Description;
                }
            }
        }
        else if (ApIds.SkillItemIdToUnlockId.TryGetValue(display.ItemId, out UnlockID skillUnlock) &&
                 ID.skillsID.TryGetValue(skillUnlock, out Type skillType))
        {
            if (itemUI.shopItemData is UnlockSkillShopItem skillShop && skillShop.unlockId == skillUnlock &&
                !string.IsNullOrEmpty(skillShop.Description))
            {
                return skillShop.Description;
            }

            foreach (var skill in Resources.FindObjectsOfTypeAll<Skill>())
            {
                if (skill != null && skill.GetType() == skillType && !string.IsNullOrEmpty(skill.Description))
                {
                    return skill.Description;
                }
            }
        }

        return GetLocalApItemDescription(display.ItemId);
    }

    private static string? GetLocalApItemDescription(long itemId)
    {
        if (itemId == ApIds.ProgressiveDayItemId)
        {
            return "Unlocks the next Ascension Day (Days 2-7).";
        }
        if (itemId == ApIds.UndoMoveItemId)
        {
            return "Grants +1 Undo charge per run.";
        }
        if (ApIds.HeroDeckItemIdToHeroAndDeck.TryGetValue(itemId, out var heroDeck))
        {
            string deckType = heroDeck.DeckIndex switch
            {
                0 => "Main",
                1 => "Alternative",
                _ => "Random"
            };
            return $"Unlocks {heroDeck.Hero}'s {deckType} starting deck.";
        }
        if (ApIds.HeroAbilityItemIdToHero.TryGetValue(itemId, out var abilityHero))
        {
            return $"Unlocks {abilityHero}'s special move ability.";
        }
        if (ApIds.ShopUpgradeItemIdToSlot.TryGetValue(itemId, out var shopSlot))
        {
            return $"Adds a {shopSlot.SlotType} slot to {shopSlot.Shop} Shop.";
        }
        if (ApIds.SkullFillerAmounts.TryGetValue(itemId, out int skulls))
        {
            return $"Grants {skulls} Skulls immediately.";
        }
        if (ApIds.CoinFillerAmounts.TryGetValue(itemId, out int coins))
        {
            return $"Queued reward: grants {coins} Coins in combat.";
        }
        if (ApIds.ConsumableFillerPickups.ContainsKey(itemId))
        {
            return "Queued reward: spawns a consumable in combat.";
        }
        return itemId switch
        {
            5201 => "Queued trap: skips your next turn in combat.",
            5202 => "Queued trap: deals 1 damage in combat.",
            5203 => "Queued trap: applies Curse in combat.",
            5204 => "Queued trap: removes a consumable in combat.",
            5205 => "Queued trap: spawns a Charger enemy in combat.",
            _ => null
        };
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
    [HarmonyPatch(typeof(Shop), "InstantiateShopUpgradeItem")]
    private static bool InstantiateShopUpgradeItemPrefix(Shop __instance)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !Plugin.Instance.Client.ActiveSlotData.RandomizeShopUpgrades)
        {
            return true;
        }

        // In AP, purchase state (GetPossibleShopUpgrades) and unlock state (IsFullyUpgraded) are
        // decoupled: if all upgrade checks for this shop are bought before its slot items are
        // received, IsFullyUpgraded is false while GetPossibleShopUpgrades is empty, which would
        // throw ArgumentOutOfRangeException in MyRandom.NextRandomUniform.
        var possible = Traverse.Create(__instance).Method("GetPossibleShopUpgrades").GetValue<List<ShopItemData>>();
        return possible != null && possible.Count > 0;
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
