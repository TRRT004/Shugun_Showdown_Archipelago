using System;
using System.Collections.Generic;
using System.Linq;
using AgentEnums;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using ProgressionEnums;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;

namespace ShogunShowdown.Archipelago.Gameplay;

public sealed class GoalAndDeathLinkManager
{
    private readonly ArchipelagoClient _client;
    private EventsManager? _subscribedEventsManager;
    private bool _goalSent;
    private bool _incomingDeathLinkActive;

    public GoalAndDeathLinkManager(ArchipelagoClient client)
    {
        _client = client;
        _client.OnDeathLinkReceived += HandleDeathLinkReceived;
    }

    public void ResetForNewSession()
    {
        _goalSent = false;
        _incomingDeathLinkActive = false;
    }

    public void EnsureSubscribed()
    {
        var current = EventsManager.Instance;
        if (current == null || current == _subscribedEventsManager)
        {
            return;
        }

        current.GameOver.AddListener(OnGameOver);
        current.HeroStampObtained.AddListener(OnHeroStampObtained);
        _subscribedEventsManager = current;
    }

    private void OnHeroStampObtained(HeroStamp _)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;
        EvaluateGoal();
    }

    private void OnGameOver(bool victory)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;

        if (!victory)
        {
            if (_client.ActiveSlotData.DeathLink && !_incomingDeathLinkActive)
            {
                string heroName = Globals.Hero != null ? Globals.Hero.HeroEnum.ToString() : "Hero";
                _client.SendDeathLink($"{_client.SlotName} ({heroName}) fell on Day {Globals.Day}.");
            }
            return;
        }

        if (Globals.Hero != null)
        {
            var state = Plugin.Instance.ApState;
            if (!state.ClearedHeroDays.TryGetValue(Globals.Hero.HeroEnum, out var days))
            {
                days = new HashSet<int>();
                state.ClearedHeroDays[Globals.Hero.HeroEnum] = days;
            }
            days.Add(Math.Clamp(Globals.Day, 1, 7));
            state.Save();
        }

        EvaluateGoal();
    }

    public void EvaluateGoal()
    {
        if (_goalSent || !_client.IsConnected)
        {
            return;
        }

        var slotData = _client.ActiveSlotData;
        var state = Plugin.Instance.ApState;
        bool achieved = false;

        switch (slotData.GoalType)
        {
            case 0: // beat_the_shogun
            {
                int qualifyingHeroes = state.ClearedHeroDays.Count(kvp => kvp.Value.Any(d => d >= slotData.GoalDay));
                achieved = qualifyingHeroes >= slotData.GoalHeroes;
                break;
            }
            case 1: // beat_corrupted_soul (Day 7)
            {
                int qualifyingHeroes = state.ClearedHeroDays.Count(kvp => kvp.Value.Contains(7));
                achieved = qualifyingHeroes >= slotData.GoalHeroes;
                break;
            }
            case 2: // red_stamps
            case 3: // black_stamps
            {
                bool blackOnly = slotData.GoalType == 3;
                achieved = CheckStampGoal(blackOnly, slotData.StampGoalMode, slotData.StampGoalCount);
                break;
            }
        }

        if (achieved)
        {
            _goalSent = true;
            _client.SendGoalComplete();
            Plugin.Instance.NotificationBridge.PushInGame("Archipelago Goal Completed!");
            Plugin.Instance.ChatUI.PushSystemNotice("Archipelago Goal Completed!", "#00FF7F");
        }
    }

    private static bool CheckStampGoal(bool blackOnly, string mode, int requiredCount)
    {
        var save = SaveDataManager.Instance?.saveData;
        if (save?.characterSaveData == null) return false;

        var perHeroCounts = new List<int>();
        foreach (var charData in save.characterSaveData)
        {
            int count = blackOnly
                ? (charData.ultimateStamps?.Count ?? 0)
                : (charData.stamps?.Count ?? 0);
            perHeroCounts.Add(count);
        }

        if (string.Equals(mode, "single_hero", StringComparison.OrdinalIgnoreCase))
        {
            return perHeroCounts.Any(c => c >= requiredCount);
        }

        return perHeroCounts.Sum() >= requiredCount;
    }

    private void HandleDeathLinkReceived(DeathLink link)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !_client.ActiveSlotData.DeathLink)
        {
            return;
        }

        string msg = string.IsNullOrEmpty(link.Cause)
            ? $"DeathLink from {link.Source}!"
            : $"DeathLink ({link.Source}): {link.Cause}";

        Plugin.Instance.NotificationBridge.PushInGame(msg);
        Plugin.Instance.ChatUI.PushSystemNotice(msg, "#FA8072");

        if (Globals.Hero == null || CombatSceneManager.Instance == null || CombatSceneManager.Instance.Room is CampRoom)
        {
            return;
        }

        _incomingDeathLinkActive = true;
        try
        {
            Globals.Hero.Die();
        }
        finally
        {
            _incomingDeathLinkActive = false;
        }
    }
}
