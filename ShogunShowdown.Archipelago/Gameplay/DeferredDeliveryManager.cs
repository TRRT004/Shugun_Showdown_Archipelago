using System;
using System.Collections.Generic;
using System.Linq;
using AgentEnums;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Gameplay;

public sealed class DeferredDeliveryManager
{
    private EventsManager? _subscribedEventsManager;

    public int TurnsUntilNextFiller { get; private set; }
    public int TurnsUntilNextTrap { get; private set; }

    public void EnsureSubscribed()
    {
        var current = EventsManager.Instance;
        if (current == null || current == _subscribedEventsManager)
        {
            return;
        }

        current.BeginRun.AddListener(OnBeginRun);
        current.BeginningOfCombatTurn.AddListener(OnBeginningOfCombatTurn);
        current.GameOver.AddListener(OnGameOver);
        _subscribedEventsManager = current;
    }

    public void ResetCounters(SlotData slotData)
    {
        TurnsUntilNextFiller = slotData.FillerReleaseCooldown;
        TurnsUntilNextTrap = slotData.TrapReleaseCooldown;
    }

    private void OnBeginRun()
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;
        ResetCounters(Plugin.Instance.Client.ActiveSlotData);
    }

    private void OnGameOver(bool victory)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;

        var state = Plugin.Instance.ApState;
        if (!victory && state.PendingRunTraps.Count > 0)
        {
            // Clear leftover traps on death to prevent death spirals, while preserving positive run fillers.
            int cleared = state.PendingRunTraps.Count;
            state.PendingRunTraps.Clear();
            state.Save();
            Plugin.Logger.LogInfo($"Cleared {cleared} leftover queued trap(s) on death.");
        }
    }

    private void OnBeginningOfCombatTurn()
    {
        if (!SaveIsolationPatches.IsApProfileActive || CombatSceneManager.Instance == null)
        {
            return;
        }

        if (CombatSceneManager.Instance.Room is not CombatRoom combatRoom ||
            CombatManager.Instance == null ||
            CombatManager.Instance.Enemies.Count == 0)
        {
            return;
        }

        var state = Plugin.Instance.ApState;
        var slotData = Plugin.Instance.Client.ActiveSlotData;
        bool dirty = false;

        if (state.PendingRunFillers.Count > 0)
        {
            TurnsUntilNextFiller--;
            if (TurnsUntilNextFiller <= 0)
            {
                long fillerId = state.PendingRunFillers[0];
                if (TryDeliverFiller(fillerId, combatRoom))
                {
                    state.PendingRunFillers.RemoveAt(0);
                    TurnsUntilNextFiller = slotData.FillerReleaseCooldown;
                    dirty = true;
                }
                else
                {
                    TurnsUntilNextFiller = 1;
                }
            }
        }
        else
        {
            TurnsUntilNextFiller = slotData.FillerReleaseCooldown;
        }

        if (state.PendingRunTraps.Count > 0)
        {
            TurnsUntilNextTrap--;
            if (TurnsUntilNextTrap <= 0)
            {
                long trapId = state.PendingRunTraps[0];
                if (TryDeliverTrap(trapId, combatRoom))
                {
                    state.PendingRunTraps.RemoveAt(0);
                    TurnsUntilNextTrap = slotData.TrapReleaseCooldown;
                    dirty = true;
                }
                else
                {
                    TurnsUntilNextTrap = 1;
                }
            }
        }
        else
        {
            TurnsUntilNextTrap = slotData.TrapReleaseCooldown;
        }

        if (dirty)
        {
            state.Save();
        }
    }

    private static bool TryDeliverFiller(long itemId, CombatRoom combatRoom)
    {
        if (Globals.Hero == null || PickupFactory.Instance == null)
        {
            return false;
        }

        if (ApIds.CoinFillerAmounts.TryGetValue(itemId, out int coins))
        {
            Globals.Coins += coins;
            SoundEffectsManager.Instance?.Play("MoneySpent");
            Notify($"AP Reward: +{coins} Coins");
            return true;
        }

        if (ApIds.ConsumableFillerPickups.TryGetValue(itemId, out var pickupEnum))
        {
            Cell? targetCell = FindFreeCell(combatRoom) ?? Globals.Hero.Cell;
            if (targetCell == null) return false;

            PickupFactory.Instance.InstantiatePickup(pickupEnum, targetCell);
            Notify($"AP Reward: {GetItemDisplayName(itemId)} dropped!");
            return true;
        }

        return false;
    }

    private static bool TryDeliverTrap(long itemId, CombatRoom combatRoom)
    {
        if (Globals.Hero == null)
        {
            return false;
        }

        switch (itemId)
        {
            case ApIds.TrapSkipTurn:
                if (!Globals.Hero.AllowWait) return false;
                Globals.Hero.Wait();
                Notify("AP Trap: Skip a Turn!");
                return true;

            case ApIds.TrapTakeDamage:
                Globals.Hero.ReceiveAttack(new Hit(1, isDirectional: false), null);
                SoundEffectsManager.Instance?.Play("CombatHit");
                Notify("AP Trap: Took 1 Damage!");
                return true;

            case ApIds.TrapGetCursed:
                Globals.Hero.ApplyCurseStatus();
                Notify("AP Trap: Got Cursed!");
                return true;

            case ApIds.TrapLoseConsumable:
                if (PotionsManager.Instance != null && PotionsManager.Instance.HeldPotions.Length > 0)
                {
                    var held = PotionsManager.Instance.HeldPotions;
                    var victim = held[UnityEngine.Random.Range(0, held.Length)];
                    UnityEngine.Object.Destroy(victim.gameObject);
                    Notify("AP Trap: Lost a Consumable!");
                }
                else
                {
                    Notify("AP Trap: Lose a Consumable (none held)");
                }
                return true;

            case ApIds.TrapSpawnCharger:
                if (AgentsFactory.Instance == null) return false;
                var spawnCell = FindUnoccupiedCell(combatRoom);
                if (spawnCell == null) return false;

                var charger = AgentsFactory.Instance.InstantiateEnemy(EnemyEnum.Charger, combatRoom.transform);
                new Wave(new[] { charger }, 1, 1f, summoned: true).Spawn(combatRoom);
                Notify("AP Trap: Spawned a Charger!");
                return true;

            default:
                return false;
        }
    }

    private static Cell? FindFreeCell(CombatRoom room)
    {
        if (room.Grid?.Cells == null) return null;
        var free = room.Grid.Cells.Where(c => c != null && c.Agent == null).ToList();
        return free.Count > 0 ? free[UnityEngine.Random.Range(0, free.Count)] : null;
    }

    private static Cell? FindUnoccupiedCell(CombatRoom room)
    {
        if (room.Grid?.Cells == null) return null;
        var free = room.Grid.Cells.Where(c => c != null && c.Agent == null).ToList();
        return free.Count > 0 ? free[UnityEngine.Random.Range(0, free.Count)] : null;
    }

    private static void Notify(string text)
    {
        Plugin.Instance.NotificationBridge.PushInGame(text);
        Plugin.Instance.ChatUI.PushSystemNotice(text);
    }

    public static string GetItemDisplayName(long itemId) => itemId switch
    {
        5103 => "5 Coins",
        5104 => "10 Coins",
        5105 => "Edamame",
        5106 => "Cool Up",
        5107 => "Mass Ice",
        5108 => "Shield",
        5109 => "Mass Curse",
        5110 => "Mass Poison",
        5111 => "D6",
        5112 => "Rain of Mirrors",
        5201 => "Skip a Turn",
        5202 => "Take 1 Damage",
        5203 => "Get Cursed",
        5204 => "Lose a Consumable",
        5205 => "Spawn a Charger",
        _ => $"Item #{itemId}"
    };
}
