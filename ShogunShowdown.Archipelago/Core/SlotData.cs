using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace ShogunShowdown.Archipelago.Core;

public sealed class HeroStartConfig
{
    public string Tileset { get; set; } = "default";
    public bool Ability { get; set; }
}

public sealed class SlotData
{
    public Dictionary<string, HeroStartConfig> StartingHeroes { get; } = new(StringComparer.OrdinalIgnoreCase);
    public int StartingTiles { get; private set; } = 8;
    public int StartingSkills { get; private set; } = 17;
    public bool ProgressiveDays { get; private set; } = true;
    public int LogicDifficulty { get; private set; } = 1;
    public bool DeathLink { get; private set; }
    public bool IncludeAchievements { get; private set; }
    public int RegionSanity { get; private set; }
    public int WaveSanity { get; private set; }
    public int GoalType { get; private set; }
    public int GoalDay { get; private set; } = 1;
    public int GoalHeroes { get; private set; } = 1;
    public string StampGoalMode { get; private set; } = "total";
    public int StampGoalCount { get; private set; } = 5;
    public int StampsAsChecks { get; private set; }
    public int HeroClearsSanity { get; private set; }
    public bool EnemySanity { get; private set; }
    public int TrapReleaseCooldown { get; private set; } = 3;
    public int TrapPercentage { get; private set; } = 3;
    public Dictionary<string, int> TrapWeights { get; } = new(StringComparer.OrdinalIgnoreCase);
    public int FillerReleaseCooldown { get; private set; } = 1;
    public int SkullMultiplier { get; private set; } = 1;
    public bool RandomizeShopUpgrades { get; private set; } = true;
    public bool SkipPostVictoryCutscenes { get; private set; }
    public bool ShowBossHp { get; private set; } = true;
    public bool ShowCorruptedSoulHp { get; private set; }
    public bool FreeRandomDeckReroll { get; private set; } = true;
    public bool RevealMap { get; private set; } = true;
    public int MaxUndoCharges { get; private set; }
    public int StartingUndoCharges { get; private set; }

    public static SlotData FromDictionary(IReadOnlyDictionary<string, object>? raw)
    {
        var data = new SlotData();
        if (raw == null)
        {
            return data;
        }

        data.StartingTiles = GetInt(raw, "StartingTiles", 8);
        data.StartingSkills = GetInt(raw, "StartingSkills", 17);
        data.ProgressiveDays = GetBool(raw, "ProgressiveDays", true);
        data.LogicDifficulty = GetInt(raw, "LogicDifficulty", 1);
        data.DeathLink = GetBool(raw, "DeathLink", false);
        data.IncludeAchievements = GetBool(raw, "IncludeAchievements", false);
        data.RegionSanity = GetInt(raw, "RegionSanity", 0);
        data.WaveSanity = GetInt(raw, "WaveSanity", 0);
        data.GoalType = GetInt(raw, "GoalType", 0);
        data.GoalDay = GetInt(raw, "GoalDay", 1);
        data.GoalHeroes = GetInt(raw, "GoalHeroes", 1);
        data.StampsAsChecks = GetInt(raw, "StampsAsChecks", 0);
        data.HeroClearsSanity = GetInt(raw, "HeroClearsSanity", 0);
        data.EnemySanity = GetBool(raw, "EnemySanity", false);
        data.TrapReleaseCooldown = Math.Max(1, GetInt(raw, "TrapReleaseCooldown", 3));
        data.TrapPercentage = GetInt(raw, "TrapPercentage", 3);
        data.FillerReleaseCooldown = Math.Max(1, GetInt(raw, "FillerReleaseCooldown", 1));
        data.SkullMultiplier = Math.Max(1, GetInt(raw, "SkullMultiplier", 1));
        data.RandomizeShopUpgrades = GetBool(raw, "RandomizeShopUpgrades", true);
        data.SkipPostVictoryCutscenes = GetBool(raw, "SkipPostVictoryCutscenes", false);
        data.ShowBossHp = GetBool(raw, "ShowBossHp", true);
        data.ShowCorruptedSoulHp = GetBool(raw, "ShowCorruptedSoulHp", false);
        data.FreeRandomDeckReroll = GetBool(raw, "FreeRandomDeckReroll", true);
        data.RevealMap = GetBool(raw, "RevealMap", true);
        data.MaxUndoCharges = Math.Clamp(GetInt(raw, "MaxUndoCharges", 0), 0, 2);
        data.StartingUndoCharges = Math.Clamp(GetInt(raw, "StartingUndoCharges", 0), 0, 2);

        if (raw.TryGetValue("StartingHeroes", out var heroesObj) && heroesObj != null)
        {
            var heroesToken = JToken.FromObject(heroesObj);
            if (heroesToken is JObject heroesDict)
            {
                foreach (var prop in heroesDict.Properties())
                {
                    var cfg = new HeroStartConfig();
                    if (prop.Value.Type == JTokenType.String)
                    {
                        cfg.Tileset = prop.Value.Value<string>() ?? "default";
                    }
                    else if (prop.Value is JObject obj)
                    {
                        cfg.Tileset = obj["tileset"]?.Value<string>() ?? "default";
                        cfg.Ability = obj["ability"]?.Value<bool>() ?? false;
                    }
                    data.StartingHeroes[prop.Name] = cfg;
                }
            }
        }

        if (raw.TryGetValue("StampGoal", out var stampObj) && stampObj != null)
        {
            var stampToken = JToken.FromObject(stampObj);
            if (stampToken is JObject stampDict)
            {
                data.StampGoalMode = stampDict["mode"]?.Value<string>() ?? "total";
                data.StampGoalCount = stampDict["count"]?.Value<int>() ?? 5;
            }
        }

        if (raw.TryGetValue("TrapWeights", out var weightsObj) && weightsObj != null)
        {
            var weightsToken = JToken.FromObject(weightsObj);
            if (weightsToken is JObject weightsDict)
            {
                foreach (var prop in weightsDict.Properties())
                {
                    data.TrapWeights[prop.Name] = prop.Value.Value<int>();
                }
            }
        }

        return data;
    }

    private static int GetInt(IReadOnlyDictionary<string, object> raw, string key, int fallback)
    {
        if (!raw.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        try
        {
            return Convert.ToInt32(val);
        }
        catch
        {
            return fallback;
        }
    }

    private static bool GetBool(IReadOnlyDictionary<string, object> raw, string key, bool fallback)
    {
        if (!raw.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        try
        {
            if (val is bool b) return b;
            return Convert.ToInt32(val) != 0;
        }
        catch
        {
            return fallback;
        }
    }
}
