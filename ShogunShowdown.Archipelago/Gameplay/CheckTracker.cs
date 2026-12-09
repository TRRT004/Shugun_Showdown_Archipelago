using System;
using System.Collections.Generic;
using System.Linq;
using AgentEnums;
using HarmonyLib;
using ProgressionEnums;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;
using TileEnums;
using Utils;

namespace ShogunShowdown.Archipelago.Gameplay;

public sealed class CheckTracker
{
    private readonly ArchipelagoClient _client;
    private EventsManager? _subscribedEventsManager;
    private int _islandsClearedThisRun;

    public CheckTracker(ArchipelagoClient client)
    {
        _client = client;
    }

    public void EnsureSubscribed()
    {
        var current = EventsManager.Instance;
        if (current == null || current == _subscribedEventsManager)
        {
            return;
        }

        current.BeginRun.AddListener(OnBeginRun);
        current.EnterRoom.AddListener(OnEnterRoom);
        current.EndOfCombat.AddListener(OnEndOfCombat);
        current.IslandCleared.AddListener(OnIslandCleared);
        current.BossDied.AddListener(OnBossDied);
        current.EnemyDied.AddListener(OnEnemyDied);
        current.PickupPickedUp.AddListener(OnPickupPickedUp);
        current.PotionUsed.AddListener(OnPotionUsed);
        current.TileUpgraded.AddListener(OnTileUpgraded);
        current.ShopItemBought.AddListener(OnShopItemBought);
        current.HeroPerformedSpecialMove.AddListener(OnHeroSpecialMove);
        current.HeroStampObtained.AddListener(OnHeroStampObtained);
        current.GameOver.AddListener(OnGameOver);

        _subscribedEventsManager = current;
    }

    public void ResyncSavedChecks(ApSaveData state, SlotData slotData)
    {
        var toSend = new HashSet<long>(state.CompletedLocations);
        toSend.UnionWith(state.PurchasedMetaShopChecks);
        toSend.UnionWith(state.PurchasedShopUpgradeChecks);

        if (UnlocksManager.Instance != null)
        {
            foreach (var id in ApIds.ProgressionUnlockIds)
            {
                if (UnlocksManager.Instance.Unlocked(id))
                {
                    toSend.Add((long)id);
                }
            }

            if (slotData.IncludeAchievements)
            {
                foreach (var id in ApIds.AchievementUnlockIds)
                {
                    if (UnlocksManager.Instance.Unlocked(id))
                    {
                        toSend.Add((long)id);
                    }
                }
            }
        }

        foreach (var kvp in state.ClearedHeroDays)
        {
            if (slotData.HeroClearsSanity == 1 && kvp.Value.Count > 0)
            {
                toSend.Add(ApIds.GetHeroClearLocationId(kvp.Key));
            }
            else if (slotData.HeroClearsSanity == 2)
            {
                foreach (int day in kvp.Value)
                {
                    toSend.Add(ApIds.GetHeroDayClearLocationId(kvp.Key, day));
                }
            }
            if (kvp.Value.Any(d => d >= 4))
            {
                toSend.Add(ApIds.GetHeroTilesetLocationId(kvp.Key, isRandom: true));
            }
        }

        if (toSend.Count > 0)
        {
            _client.SendLocationChecks(toSend.ToArray());
        }
    }

    private void OnBeginRun()
    {
        _islandsClearedThisRun = 0;
    }

    private void OnEnterRoom(Room room)
    {
        if (!SaveIsolationPatches.IsApProfileActive || Progression.Instance?.CurrentLocation == null)
        {
            return;
        }

        int sanity = _client.ActiveSlotData.RegionSanity;
        if (sanity == 0) return;

        int? apIslandIndex = ResolveCurrentApIslandIndex();
        if (!apIslandIndex.HasValue) return;

        if (sanity == 1)
        {
            _client.SendLocationChecks(ApIds.GetIslandVisitLocationId(apIslandIndex.Value));
        }
        else if (sanity == 2)
        {
            int day = Math.Clamp(Globals.Day, 1, 7);
            if (apIslandIndex.Value == 12 && day != 7) return;
            _client.SendLocationChecks(ApIds.GetIslandDayVisitLocationId(day, apIslandIndex.Value));
        }
    }

    private void OnEndOfCombat()
    {
        if (!SaveIsolationPatches.IsApProfileActive || CombatSceneManager.Instance == null)
        {
            return;
        }

        if (CombatSceneManager.Instance.Room is not WaveRoom || Progression.Instance?.CurrentLocation == null)
        {
            return;
        }

        int waveSanity = _client.ActiveSlotData.WaveSanity;
        if (waveSanity == 0) return;

        int? apIslandIndex = ResolveCurrentApIslandIndex();
        if (!apIslandIndex.HasValue || apIslandIndex.Value >= ApIds.IslandWaveCounts.Length)
        {
            return;
        }

        int wave1Based = Traverse.Create(Progression.Instance).Field("iRoom").GetValue<int>() + 1;
        int maxWaves = ApIds.IslandWaveCounts[apIslandIndex.Value];
        if (wave1Based < 1 || wave1Based > maxWaves)
        {
            return;
        }

        if (waveSanity == 1)
        {
            _client.SendLocationChecks(ApIds.GetWaveLocationId(apIslandIndex.Value, wave1Based));
        }
        else if (waveSanity == 2)
        {
            int day = Math.Clamp(Globals.Day, 1, 7);
            _client.SendLocationChecks(ApIds.GetWaveDayLocationId(day, apIslandIndex.Value, wave1Based));
        }
    }

    private void OnIslandCleared((IslandEnum island, int sector) info)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;

        _islandsClearedThisRun++;
        switch (_islandsClearedThisRun)
        {
            case 3:
                _client.SendLocationChecks(ApIds.ClearThirdIslandLocationId);
                break;
            case 4:
                _client.SendLocationChecks(ApIds.ClearFourthIslandLocationId);
                break;
            case 5:
                _client.SendLocationChecks(ApIds.ClearFifthIslandLocationId);
                break;
        }
    }

    private void OnBossDied(Boss boss)
    {
        if (!SaveIsolationPatches.IsApProfileActive || boss == null) return;

        if (ApIds.BossEnumToLocationId.TryGetValue(boss.EnemyEnum, out long locId))
        {
            _client.SendLocationChecks(locId);
        }
    }

    private void OnEnemyDied(Enemy enemy)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !_client.ActiveSlotData.EnemySanity || enemy == null)
        {
            return;
        }

        if (ApIds.EnemyEnumToLocationId.TryGetValue(enemy.EnemyEnum, out long locId))
        {
            _client.SendLocationChecks(locId);
        }
    }

    private void OnPickupPickedUp(Pickup pickup)
    {
        if (!SaveIsolationPatches.IsApProfileActive || pickup == null) return;

        // Pickup.PickUp() invokes PickupPickedUp before checking CanPickUp, so ForcePickUp()
        // at room end fires this event even when inventory is full (converting it to 1 coin).
        if (pickup is PotionPickup && PotionsManager.Instance != null && !PotionsManager.Instance.CanPickUpPotion)
        {
            return;
        }

        if (ApIds.PickupEnumToLocationId.TryGetValue(pickup.PickupEnum, out long locId))
        {
            _client.SendLocationChecks(locId);
        }
    }

    private void OnPotionUsed(Potion potion)
    {
        if (!SaveIsolationPatches.IsApProfileActive || potion == null) return;

        if (ApIds.PotionUseToLocationId.TryGetValue(potion.PotionEnum, out long locId))
        {
            _client.SendLocationChecks(locId);
        }
    }

    private void OnTileUpgraded(Tile tile)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;
        _client.SendLocationChecks(ApIds.FirstTileUpgradeLocationId);
    }

    private void OnShopItemBought(string _)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;
        _client.SendLocationChecks(ApIds.FirstShopPurchaseLocationId);
    }

    private void OnHeroSpecialMove(Hero hero, Dir dir)
    {
        if (!SaveIsolationPatches.IsApProfileActive) return;
        _client.SendLocationChecks(ApIds.FirstHeroAbilityUseLocationId);
    }

    private void OnHeroStampObtained(HeroStamp stamp)
    {
        if (!SaveIsolationPatches.IsApProfileActive || Globals.Hero == null) return;

        var hero = Globals.Hero;
        var checks = new List<long>();

        // Vanilla Alt Tileset check (3 stamps)
        if (hero.CharacterSaveData?.stamps != null && hero.CharacterSaveData.stamps.Count >= 3)
        {
            checks.Add(ApIds.GetHeroTilesetLocationId(hero.HeroEnum, isRandom: false));
        }

        int stampsAsChecks = _client.ActiveSlotData.StampsAsChecks;
        if (stampsAsChecks > 0)
        {
            bool isUltimate = Globals.Day >= 7 ||
                (hero.CharacterSaveData?.ultimateStamps != null && hero.CharacterSaveData.ultimateStamps.Contains(stamp));

            // Always award Red stamp check; award Black stamp check if ultimate and red_and_black is enabled
            checks.Add(ApIds.GetStampLocationId(HeroStampRank.regular, hero.HeroEnum, stamp));
            if (isUltimate && stampsAsChecks == 2)
            {
                checks.Add(ApIds.GetStampLocationId(HeroStampRank.ultimate, hero.HeroEnum, stamp));
            }
        }

        if (checks.Count > 0)
        {
            _client.SendLocationChecks(checks.ToArray());
        }
    }

    private void OnGameOver(bool victory)
    {
        if (!SaveIsolationPatches.IsApProfileActive || !victory || Globals.Hero == null)
        {
            return;
        }

        var hero = Globals.Hero.HeroEnum;
        int day = Math.Clamp(Globals.Day, 1, 7);
        var checks = new List<long>();

        // Vanilla Random Tileset check (Day 4+)
        if (day >= 4)
        {
            checks.Add(ApIds.GetHeroTilesetLocationId(hero, isRandom: true));
        }

        // Hero Clears Sanity
        int heroClearsSanity = _client.ActiveSlotData.HeroClearsSanity;
        if (heroClearsSanity == 1)
        {
            checks.Add(ApIds.GetHeroClearLocationId(hero));
        }
        else if (heroClearsSanity == 2)
        {
            checks.Add(ApIds.GetHeroDayClearLocationId(hero, day));
        }

        if (checks.Count > 0)
        {
            _client.SendLocationChecks(checks.ToArray());
        }
    }

    private static int? ResolveCurrentApIslandIndex()
    {
        var prog = Progression.Instance;
        if (prog?.CurrentLocation == null) return null;

        if (prog.InCorruptedBossSector)
        {
            return 12; // Crimson Shrine
        }

        if (ApIds.LocationEnumToApIslandIndex.TryGetValue(prog.CurrentLocation.locationEnum, out int idx))
        {
            return idx;
        }

        return null;
    }
}
