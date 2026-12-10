using System;
using System.Collections.Generic;
using System.IO;
using AgentEnums;
using Newtonsoft.Json;
using ShopStuff;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Core;

public sealed class ApSaveData
{
    public int LastProcessedItemIndex { get; set; }
    public Dictionary<HeroEnum, HashSet<int>> UnlockedHeroDecks { get; set; } = new();
    public HashSet<HeroEnum> UnlockedHeroAbilities { get; set; } = new();
    public int ProgressiveDaysReceived { get; set; }
    public Dictionary<ApIds.ShopId, Dictionary<ShopItemTypeEnum, int>> UnlockedShopSlots { get; set; } = new();
    public HashSet<long> PurchasedMetaShopChecks { get; set; } = new();
    public HashSet<long> PurchasedShopUpgradeChecks { get; set; } = new();
    public List<long> PendingRunFillers { get; set; } = new();
    public List<long> PendingRunTraps { get; set; } = new();
    public Dictionary<HeroEnum, HashSet<int>> ClearedHeroDays { get; set; } = new();
    public HashSet<long> CompletedLocations { get; set; } = new();
    public int ExtraUndoMoves { get; set; }
    public int RemainingUndoCharges { get; set; }
    public bool UndoChargesInitializedForRun { get; set; }

    [JsonIgnore]
    public string FilePath { get; private set; } = string.Empty;

    public static ApSaveData LoadOrCreate(string seed, string slot)
    {
        string path = GetFilePath(seed, slot);
        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                var loaded = JsonConvert.DeserializeObject<ApSaveData>(json);
                if (loaded != null)
                {
                    loaded.FilePath = path;
                    return loaded;
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"Failed to load AP state from '{path}': {ex.Message}");
            }
        }

        var fresh = new ApSaveData { FilePath = path };
        fresh.Save();
        return fresh;
    }

    public void Save()
    {
        if (string.IsNullOrEmpty(FilePath))
        {
            return;
        }

        try
        {
            string? dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            string tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, json);
            if (File.Exists(FilePath))
            {
                File.Replace(tempPath, FilePath, null);
            }
            else
            {
                File.Move(tempPath, FilePath);
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogError($"Failed to save AP state to '{FilePath}': {ex}");
        }
    }

    public bool HasAnyUnlockedDeck(HeroEnum hero)
    {
        return UnlockedHeroDecks.TryGetValue(hero, out var decks) && decks.Count > 0;
    }

    public bool IsDeckUnlocked(HeroEnum hero, int deckIndex)
    {
        return UnlockedHeroDecks.TryGetValue(hero, out var decks) && decks.Contains(deckIndex);
    }

    public int GetFirstUnlockedDeck(HeroEnum hero)
    {
        if (UnlockedHeroDecks.TryGetValue(hero, out var decks))
        {
            for (int i = 0; i < 3; i++)
            {
                if (decks.Contains(i)) return i;
            }
        }
        return 0;
    }

    public int GetMaxUnlockedDay(bool progressiveDaysEnabled)
    {
        if (!progressiveDaysEnabled) return 7;
        return Math.Min(7, 1 + ProgressiveDaysReceived);
    }

    public static string SanitizeFilePart(string raw)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = raw.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (Array.IndexOf(invalid, chars[i]) >= 0 || chars[i] == ' ')
            {
                chars[i] = '_';
            }
        }
        return new string(chars);
    }

    private static string GetFilePath(string seed, string slot)
    {
        string safeSeed = SanitizeFilePart(seed);
        string safeSlot = SanitizeFilePart(slot);
        return Path.Combine(Application.persistentDataPath, $"AP_{safeSeed}_{safeSlot}_ApState.json");
    }
}
