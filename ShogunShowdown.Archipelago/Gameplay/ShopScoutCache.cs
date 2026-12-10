using System;
using System.Collections.Generic;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using ShogunShowdown.Archipelago.Core;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Gameplay;

public sealed class ScoutedDisplayInfo
{
    public long ItemId { get; set; }
    public bool IsLocalPlayer { get; set; }
    public bool IsShogunShowdownItem { get; set; }
    public string ColoredName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Sprite? CustomSprite { get; set; }
    public Sprite FallbackApSprite { get; set; } = null!;
}

public sealed class ShopScoutCache
{
    private readonly ArchipelagoClient _client;
    private readonly SpriteLoader _spriteLoader;
    private readonly Dictionary<long, ScoutedDisplayInfo> _cache = new();

    public ShopScoutCache(ArchipelagoClient client, SpriteLoader spriteLoader)
    {
        _client = client;
        _spriteLoader = spriteLoader;
    }

    public void Clear()
    {
        _cache.Clear();
    }

    public void ScoutAllShops(bool includeShopUpgrades)
    {
        _cache.Clear();
        var ids = ApIds.GetAllScoutableShopLocationIds(includeShopUpgrades);
        _client.ScoutLocations(ids, results =>
        {
            foreach (var kvp in results)
            {
                _cache[kvp.Key] = BuildDisplay(kvp.Value);
            }
            Plugin.Logger.LogInfo($"Scouted {_cache.Count} shop locations.");
        });
    }

    public bool TryGetDisplay(long locationId, out ScoutedDisplayInfo info)
    {
        return _cache.TryGetValue(locationId, out info!);
    }

    private ScoutedDisplayInfo BuildDisplay(ScoutedItemInfo item)
    {
        string itemName = item.ItemDisplayName ?? $"Item #{item.ItemId}";
        string playerName = item.Player?.Name ?? "Player";
        string gameName = item.Player?.Game ?? "Archipelago";
        string hex = GetClassificationHex(item.Flags);

        int activeSlot = _client.Session?.ConnectionInfo.Slot ?? -1;
        bool isLocalPlayer = item.Player != null && item.Player.Slot == activeSlot;

        return new ScoutedDisplayInfo
        {
            ItemId = item.ItemId,
            IsLocalPlayer = isLocalPlayer,
            IsShogunShowdownItem = string.Equals(gameName, "Shogun Showdown", StringComparison.OrdinalIgnoreCase),
            ColoredName = $"<color=#{hex}>{itemName}</color>",
            Description = $"For <color=#EE00EE>{playerName}</color> ({gameName})",
            CustomSprite = _spriteLoader.TryGetCustomItemSprite(gameName, itemName, item.Flags),
            FallbackApSprite = _spriteLoader.GetDefaultLogo()
        };
    }

    private static string GetClassificationHex(ItemFlags flags)
    {
        if ((flags & ItemFlags.Advancement) != 0) return "AF99EF";
        if ((flags & ItemFlags.NeverExclude) != 0) return "6D8BE8";
        if ((flags & ItemFlags.Trap) != 0) return "FA8072";
        return "00EEEE";
    }
}
