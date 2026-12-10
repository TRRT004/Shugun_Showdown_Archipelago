using System;
using System.Collections.Generic;
using AgentEnums;
using PickupEnums;
using ProgressionEnums;
using ShopStuff;
using UnlocksID;
using static PotionsManager;

namespace ShogunShowdown.Archipelago.Core;

public static class ApIds
{
    // --- Special Item IDs ---
    public const long ProgressiveDayItemId = 5001;
    public const long UndoMoveItemId = 5401;

    // --- Hero Order (matches shogun_showdown/locations.py HERO_NAMES) ---
    public static readonly HeroEnum[] HeroOrder =
    {
        HeroEnum.Wanderer,
        HeroEnum.Ronin,
        HeroEnum.Shadow,
        HeroEnum.Jujitsuka,
        HeroEnum.ChainMaster
    };

    public static readonly HeroStamp[] StampOrder =
    {
        HeroStamp.shogunSlayer,
        HeroStamp.totalOblitaration,
        HeroStamp.swiftKiller,
        HeroStamp.comboMaster,
        HeroStamp.strategist
    };

    // --- Tiles: Item ID (2001..2043) <-> UnlockID.t_* ---
    public static readonly Dictionary<long, UnlockID> TileItemIdToUnlockId = new()
    {
        [2001] = UnlockID.t_katana,
        [2002] = UnlockID.t_arrow,
        [2003] = UnlockID.t_spear,
        [2004] = UnlockID.t_swirl,
        [2005] = UnlockID.t_charge,
        [2006] = UnlockID.t_backCharge,
        [2007] = UnlockID.t_shadowDash,
        [2008] = UnlockID.t_shuriken,
        [2009] = UnlockID.t_bo,
        [2010] = UnlockID.t_lightning,
        [2011] = UnlockID.t_curse,
        [2012] = UnlockID.t_dragon_punch,
        [2013] = UnlockID.t_grapplingHook,
        [2015] = UnlockID.t_trap,
        [2016] = UnlockID.t_smokeBomb,
        [2017] = UnlockID.t_turnAround,
        [2018] = UnlockID.t_earthImaple,
        [2019] = UnlockID.t_mirror,
        [2020] = UnlockID.t_backStrike,
        [2021] = UnlockID.t_shadowKama,
        [2022] = UnlockID.t_tetsubo,
        [2023] = UnlockID.t_kunai,
        [2024] = UnlockID.t_bladeOfPatience,
        [2025] = UnlockID.t_dash,
        [2026] = UnlockID.t_crossbow,
        [2027] = UnlockID.t_swapToss,
        [2028] = UnlockID.t_originOfSymmetry,
        [2029] = UnlockID.t_tanegashima,
        [2030] = UnlockID.t_scarStrike,
        [2031] = UnlockID.t_signatureMove,
        [2032] = UnlockID.t_meteorHammer,
        [2033] = UnlockID.t_kiPush,
        [2034] = UnlockID.t_twinTessen,
        [2035] = UnlockID.t_backShadowDash,
        [2036] = UnlockID.t_sai,
        [2037] = UnlockID.t_blazingSuisei,
        [2038] = UnlockID.t_mon,
        [2039] = UnlockID.t_hookblade,
        [2040] = UnlockID.t_nagiboku,
        [2041] = UnlockID.t_chakram,
        [2042] = UnlockID.t_backsmokebomb,
        [2043] = UnlockID.t_thorns
    };

    // --- Skills: Item ID (4101..4136) <-> UnlockID.s_* ---
    public static readonly Dictionary<long, UnlockID> SkillItemIdToUnlockId = new()
    {
        [4101] = UnlockID.s_backstabber,
        [4102] = UnlockID.s_dynamicboost,
        [4103] = UnlockID.s_sniper,
        [4104] = UnlockID.s_mindfulness,
        [4105] = UnlockID.s_combocoin,
        [4106] = UnlockID.s_comborecharge,
        [4107] = UnlockID.s_triplecomboheal,
        [4108] = UnlockID.s_combocurse,
        [4109] = UnlockID.s_healthy,
        [4110] = UnlockID.s_bigpockets,
        [4111] = UnlockID.s_fortress,
        [4112] = UnlockID.s_unfriendlyfire,
        [4113] = UnlockID.s_reactiveshield,
        [4114] = UnlockID.s_shieldretention,
        [4115] = UnlockID.s_twowaymove,
        [4116] = UnlockID.s_quickrecovery,
        [4117] = UnlockID.s_damagingmove,
        [4118] = UnlockID.s_combodeal,
        [4119] = UnlockID.s_cursingmove,
        [4120] = UnlockID.s_monomancer,
        [4121] = UnlockID.s_karma,
        [4122] = UnlockID.s_closecombat,
        [4123] = UnlockID.s_centraldominion,
        [4124] = UnlockID.s_kobushicombo,
        [4125] = UnlockID.s_comboboon,
        [4126] = UnlockID.s_chillingblood,
        [4127] = UnlockID.s_ironskin,
        [4128] = UnlockID.s_chikaracrush,
        [4129] = UnlockID.s_mamushimove,
        [4130] = UnlockID.s_twofaceddancer,
        [4131] = UnlockID.s_chillingcombo,
        [4132] = UnlockID.s_oddcurse,
        [4133] = UnlockID.s_overflowguard,
        [4134] = UnlockID.s_rogueretail,
        [4135] = UnlockID.s_fenghuangfeather,
        [4136] = UnlockID.s_seiryuscale
    };

    // --- Hero Decks: Item ID (3101..3305) -> (HeroEnum, DeckIndex 0=Main, 1=Alt, 2=Random) ---
    public static readonly Dictionary<long, (HeroEnum Hero, int DeckIndex)> HeroDeckItemIdToHeroAndDeck = new()
    {
        [3101] = (HeroEnum.Wanderer, 0),
        [3102] = (HeroEnum.Ronin, 0),
        [3103] = (HeroEnum.Shadow, 0),
        [3104] = (HeroEnum.Jujitsuka, 0),
        [3105] = (HeroEnum.ChainMaster, 0),
        [3201] = (HeroEnum.Wanderer, 1),
        [3202] = (HeroEnum.Ronin, 1),
        [3203] = (HeroEnum.Shadow, 1),
        [3204] = (HeroEnum.Jujitsuka, 1),
        [3205] = (HeroEnum.ChainMaster, 1),
        [3301] = (HeroEnum.Wanderer, 2),
        [3302] = (HeroEnum.Ronin, 2),
        [3303] = (HeroEnum.Shadow, 2),
        [3304] = (HeroEnum.Jujitsuka, 2),
        [3305] = (HeroEnum.ChainMaster, 2)
    };

    public static readonly Dictionary<HeroEnum, UnlockID> HeroEnumToUnlockId = new()
    {
        [HeroEnum.Wanderer] = UnlockID.h_wanderer,
        [HeroEnum.Ronin] = UnlockID.h_ronin,
        [HeroEnum.Shadow] = UnlockID.h_shadow,
        [HeroEnum.Jujitsuka] = UnlockID.h_jujitsuka,
        [HeroEnum.ChainMaster] = UnlockID.h_chainmaster
    };

    // --- Hero Abilities: Item ID (3401..3405) -> HeroEnum ---
    public static readonly Dictionary<long, HeroEnum> HeroAbilityItemIdToHero = new()
    {
        [3401] = HeroEnum.Wanderer,
        [3402] = HeroEnum.Ronin,
        [3403] = HeroEnum.Shadow,
        [3404] = HeroEnum.Jujitsuka,
        [3405] = HeroEnum.ChainMaster
    };

    // --- Shop Upgrade Items (5301..5316) -> (ShopKey, ShopItemTypeEnum) ---
    public enum ShopId
    {
        MoonlitPort,
        Warring,
        Guarding,
        Dancer,
        Combo
    }

    public static readonly Dictionary<long, (ShopId Shop, ShopItemTypeEnum SlotType)> ShopUpgradeItemIdToSlot = new()
    {
        [5301] = (ShopId.MoonlitPort, ShopItemTypeEnum.skill),
        [5303] = (ShopId.MoonlitPort, ShopItemTypeEnum.consumable),
        [5304] = (ShopId.MoonlitPort, ShopItemTypeEnum.service),
        [5305] = (ShopId.Warring, ShopItemTypeEnum.skill),
        [5306] = (ShopId.Warring, ShopItemTypeEnum.consumable),
        [5307] = (ShopId.Warring, ShopItemTypeEnum.service),
        [5308] = (ShopId.Guarding, ShopItemTypeEnum.skill),
        [5309] = (ShopId.Guarding, ShopItemTypeEnum.consumable),
        [5310] = (ShopId.Guarding, ShopItemTypeEnum.service),
        [5311] = (ShopId.Dancer, ShopItemTypeEnum.skill),
        [5312] = (ShopId.Dancer, ShopItemTypeEnum.consumable),
        [5313] = (ShopId.Dancer, ShopItemTypeEnum.service),
        [5314] = (ShopId.Combo, ShopItemTypeEnum.skill),
        [5315] = (ShopId.Combo, ShopItemTypeEnum.consumable),
        [5316] = (ShopId.Combo, ShopItemTypeEnum.service)
    };

    // --- Shop Upgrade Locations (6100..6115) ---
    // Note: Moonlit Port Skill Slot has count=2 (6100, 6101)
    public static readonly Dictionary<(ShopId Shop, ShopItemTypeEnum SlotType), long[]> ShopSlotToLocationIds = new()
    {
        [(ShopId.MoonlitPort, ShopItemTypeEnum.skill)] = new long[] { 6100, 6101 },
        [(ShopId.MoonlitPort, ShopItemTypeEnum.consumable)] = new long[] { 6102 },
        [(ShopId.MoonlitPort, ShopItemTypeEnum.service)] = new long[] { 6103 },
        [(ShopId.Warring, ShopItemTypeEnum.skill)] = new long[] { 6104 },
        [(ShopId.Warring, ShopItemTypeEnum.consumable)] = new long[] { 6105 },
        [(ShopId.Warring, ShopItemTypeEnum.service)] = new long[] { 6106 },
        [(ShopId.Guarding, ShopItemTypeEnum.skill)] = new long[] { 6107 },
        [(ShopId.Guarding, ShopItemTypeEnum.consumable)] = new long[] { 6108 },
        [(ShopId.Guarding, ShopItemTypeEnum.service)] = new long[] { 6109 },
        [(ShopId.Dancer, ShopItemTypeEnum.skill)] = new long[] { 6110 },
        [(ShopId.Dancer, ShopItemTypeEnum.consumable)] = new long[] { 6111 },
        [(ShopId.Dancer, ShopItemTypeEnum.service)] = new long[] { 6112 },
        [(ShopId.Combo, ShopItemTypeEnum.skill)] = new long[] { 6113 },
        [(ShopId.Combo, ShopItemTypeEnum.consumable)] = new long[] { 6114 },
        [(ShopId.Combo, ShopItemTypeEnum.service)] = new long[] { 6115 }
    };

    // --- Fillers (5100..5112) ---
    public static readonly Dictionary<long, int> SkullFillerAmounts = new()
    {
        [5100] = 1,
        [5101] = 2,
        [5102] = 10
    };

    public static readonly Dictionary<long, int> CoinFillerAmounts = new()
    {
        [5103] = 5,
        [5104] = 10
    };

    public static readonly Dictionary<long, PickupEnum> ConsumableFillerPickups = new()
    {
        [5105] = PickupEnum.Edamame,
        [5106] = PickupEnum.CoolUp,
        [5107] = PickupEnum.MassIce,
        [5108] = PickupEnum.Shield,
        [5109] = PickupEnum.MassCurse,
        [5110] = PickupEnum.MassPoison,
        [5111] = PickupEnum.D6,
        [5112] = PickupEnum.RainOfMirrors
    };

    // --- Traps (5201..5205) ---
    public const long TrapSkipTurn = 5201;
    public const long TrapTakeDamage = 5202;
    public const long TrapGetCursed = 5203;
    public const long TrapLoseConsumable = 5204;
    public const long TrapSpawnCharger = 5205;

    // --- Progression & Achievement Locations (1000..1400) ---
    // Mirrors UnlockID.q_* directly (every UnlockID value == AP location ID).
    public static readonly HashSet<UnlockID> ProgressionUnlockIds = new()
    {
        UnlockID.q_first_island_cleared,
        UnlockID.q_daimyo_1_defeated,
        UnlockID.q_daimyo_2_defeated,
        UnlockID.q_daimyo_3_defeated,
        UnlockID.q_second_island_cleared,
        UnlockID.q_shogun_defeated,
        UnlockID.q_shogun_day_2_defeated,
        UnlockID.q_shogun_day_3_defeated,
        UnlockID.q_shogun_day_4_defeated,
        UnlockID.q_shogun_day_5_defeated,
        UnlockID.q_shogun_day_6_defeated,
        UnlockID.q_shogun_day_7_defeated,
        UnlockID.q_unlock_everything,
        UnlockID.q_triple_combo,
        UnlockID.q_quadruple_combo,
        UnlockID.q_puppet_master,
        UnlockID.q_stingy,
        UnlockID.q_max_out_tile,
        UnlockID.q_sniper,
        UnlockID.q_colossal_attack,
        UnlockID.q_honorable_death,
        UnlockID.q_swift_killer_hero_stamp,
        UnlockID.q_strategist_hero_stamp,
        UnlockID.q_combo_hero_stamp,
        UnlockID.q_obliteration_hero_stamp
    };

    public static readonly HashSet<UnlockID> AchievementUnlockIds = new()
    {
        UnlockID.q_quintuple_combo,
        UnlockID.q_blitz_deck,
        UnlockID.q_juggernaut_deck,
        UnlockID.q_trusty_weapons,
        UnlockID.q_frugal_fighter,
        UnlockID.q_one_way_warrior,
        UnlockID.q_short_play,
        UnlockID.q_no_skills,
        UnlockID.q_all_stamps_for_hero,
        UnlockID.q_win_with_all_heroes,
        UnlockID.q_true_mastery
    };

    // --- Meta-Shop Locations (6000..6052) <-> UnlockID ---
    public static readonly Dictionary<UnlockID, long> MetaShopUnlockIdToLocationId = new()
    {
        [UnlockID.t_bo] = 6000,
        [UnlockID.t_lightning] = 6001,
        [UnlockID.t_curse] = 6002,
        [UnlockID.t_dragon_punch] = 6003,
        [UnlockID.t_grapplingHook] = 6004,
        [UnlockID.t_trap] = 6005,
        [UnlockID.t_smokeBomb] = 6006,
        [UnlockID.t_turnAround] = 6007,
        [UnlockID.t_earthImaple] = 6008,
        [UnlockID.t_mirror] = 6009,
        [UnlockID.t_backStrike] = 6010,
        [UnlockID.t_shadowKama] = 6011,
        [UnlockID.t_tetsubo] = 6012,
        [UnlockID.t_kunai] = 6013,
        [UnlockID.t_bladeOfPatience] = 6014,
        [UnlockID.t_dash] = 6015,
        [UnlockID.t_crossbow] = 6016,
        [UnlockID.t_swapToss] = 6017,
        [UnlockID.t_originOfSymmetry] = 6018,
        [UnlockID.t_tanegashima] = 6019,
        [UnlockID.t_scarStrike] = 6020,
        [UnlockID.t_signatureMove] = 6021,
        [UnlockID.t_meteorHammer] = 6022,
        [UnlockID.t_kiPush] = 6023,
        [UnlockID.t_twinTessen] = 6024,
        [UnlockID.t_backShadowDash] = 6025,
        [UnlockID.t_sai] = 6026,
        [UnlockID.t_blazingSuisei] = 6027,
        [UnlockID.t_mon] = 6028,
        [UnlockID.t_hookblade] = 6029,
        [UnlockID.t_nagiboku] = 6030,
        [UnlockID.t_chakram] = 6031,
        [UnlockID.t_backsmokebomb] = 6032,
        [UnlockID.t_thorns] = 6033,
        [UnlockID.s_combodeal] = 6034,
        [UnlockID.s_cursingmove] = 6035,
        [UnlockID.s_monomancer] = 6036,
        [UnlockID.s_karma] = 6037,
        [UnlockID.s_closecombat] = 6038,
        [UnlockID.s_centraldominion] = 6039,
        [UnlockID.s_kobushicombo] = 6040,
        [UnlockID.s_comboboon] = 6041,
        [UnlockID.s_chillingblood] = 6042,
        [UnlockID.s_ironskin] = 6043,
        [UnlockID.s_chikaracrush] = 6044,
        [UnlockID.s_mamushimove] = 6045,
        [UnlockID.s_twofaceddancer] = 6046,
        [UnlockID.s_chillingcombo] = 6047,
        [UnlockID.s_oddcurse] = 6048,
        [UnlockID.s_overflowguard] = 6049,
        [UnlockID.s_rogueretail] = 6050,
        [UnlockID.s_fenghuangfeather] = 6051,
        [UnlockID.s_seiryuscale] = 6052
    };

    // --- Hero Tileset Unlock Locations (6200..6209) ---
    public static long GetHeroTilesetLocationId(HeroEnum hero, bool isRandom)
    {
        int heroIdx = Array.IndexOf(HeroOrder, hero);
        return 6200 + (heroIdx * 2) + (isRandom ? 1 : 0);
    }

    // --- Extra Island Clears (6210..6212) ---
    public const long ClearThirdIslandLocationId = 6210;
    public const long ClearFourthIslandLocationId = 6211;
    public const long ClearFifthIslandLocationId = 6212;

    // --- Boss Locations (6213..6219) ---
    public static readonly Dictionary<EnemyEnum, long> BossEnumToLocationId = new()
    {
        [EnemyEnum.KowaBoss] = 6213,
        [EnemyEnum.BaruBoss] = 6214,
        [EnemyEnum.IwaoBoss] = 6215,
        [EnemyEnum.TwinMainBoss] = 6216,
        [EnemyEnum.TwinSideBoss] = 6216,
        [EnemyEnum.FumikoBoss] = 6217,
        [EnemyEnum.SatoBoss] = 6218,
        [EnemyEnum.ReiBoss] = 6219
    };

    // --- Island Visit Locations (6300..6312 & 6313..6397) ---
    // Island order in shogun_showdown/locations.py Island enum (0..12):
    // 0: Bamboo Grove, 1: Whispering Caves, 2: Hibiku Wastelands, 3: Moonlit Port,
    // 4: Spirit Gateway, 5: Forsaken Grounds, 6: Hot Springs, 7: Theatre of Illusions,
    // 8: Hideyoshi's Keep, 9: Nobunaga's Fortress, 10: Ieyasu's Garden,
    // 11: The Shogun's Castle, 12: Crimson Shrine
    public static readonly Dictionary<LocationEnum, int> LocationEnumToApIslandIndex = new()
    {
        [LocationEnum.BambooGrove] = 0,
        [LocationEnum.WaterfallCaves] = 1,
        [LocationEnum.AncientBattleground] = 2,
        [LocationEnum.PortCity] = 3,
        [LocationEnum.TempleGate] = 4,
        [LocationEnum.Graveyard] = 5,
        [LocationEnum.HotSprings] = 6,
        [LocationEnum.TheatreOfIllusions] = 7,
        [LocationEnum.HideyoshiKeep] = 8,
        [LocationEnum.NobunagaFortress] = 9,
        [LocationEnum.IeyasuGarden] = 10,
        [LocationEnum.ShogunCastle] = 11
    };

    public static long GetIslandVisitLocationId(int apIslandIndex) => 6300 + apIslandIndex;

    public static long GetIslandDayVisitLocationId(int day, int apIslandIndex)
    {
        // Days 1..6 have 12 islands (0..11); Day 7 has 13 islands (0..12).
        return 6313 + ((day - 1) * 12) + apIslandIndex;
    }

    // --- Stamp Locations (6400..6449) ---
    public static long GetStampLocationId(HeroStampRank rank, HeroEnum hero, HeroStamp stamp)
    {
        int heroIdx = Array.IndexOf(HeroOrder, hero);
        int stampIdx = Array.IndexOf(StampOrder, stamp);
        int baseOffset = rank == HeroStampRank.ultimate ? 6425 : 6400;
        return baseOffset + (heroIdx * 5) + stampIdx;
    }

    // --- Hero Clear Locations (6500..6539) ---
    public static long GetHeroClearLocationId(HeroEnum hero) => 6500 + Array.IndexOf(HeroOrder, hero);

    public static long GetHeroDayClearLocationId(HeroEnum hero, int day)
    {
        int heroIdx = Array.IndexOf(HeroOrder, hero);
        return 6505 + (heroIdx * 7) + (day - 1);
    }

    // --- Enemy Bestiary Locations (6600..6620) ---
    public static readonly Dictionary<EnemyEnum, long> EnemyEnumToLocationId = new()
    {
        [EnemyEnum.Archer] = 6600,
        [EnemyEnum.Charger] = 6601,
        [EnemyEnum.Grappler] = 6602,
        [EnemyEnum.Shinobi] = 6603,
        [EnemyEnum.Guardian] = 6604,
        [EnemyEnum.ShadowDasher] = 6605,
        [EnemyEnum.YariMaster] = 6606,
        [EnemyEnum.Summoner] = 6607,
        [EnemyEnum.TwinTachi] = 6608,
        [EnemyEnum.Ashigaru] = 6609,
        [EnemyEnum.ShogunSummoner] = 6610,
        [EnemyEnum.Shielder] = 6611,
        [EnemyEnum.Sniper] = 6612,
        [EnemyEnum.Barricade] = 6613,
        [EnemyEnum.Strider] = 6614,
        [EnemyEnum.BlightCharger] = 6615,
        [EnemyEnum.Warden] = 6616,
        [EnemyEnum.Kabukai] = 6617,
        [EnemyEnum.Thorns] = 6618,
        [EnemyEnum.Swapper] = 6619,
        [EnemyEnum.CorruptedProgeny] = 6620
    };

    // --- Consumable Pickup (6700..6707) & Use (6708..6715) ---
    public static readonly Dictionary<PickupEnum, long> PickupEnumToLocationId = new()
    {
        [PickupEnum.Edamame] = 6700,
        [PickupEnum.CoolUp] = 6701,
        [PickupEnum.Shield] = 6702,
        [PickupEnum.D6] = 6703,
        [PickupEnum.MassCurse] = 6704,
        [PickupEnum.MassIce] = 6705,
        [PickupEnum.MassPoison] = 6706,
        [PickupEnum.RainOfMirrors] = 6707
    };

    public static readonly Dictionary<PotionEnum, long> PotionUseToLocationId = new()
    {
        [PotionEnum.Edamame] = 6708,
        [PotionEnum.CoolUp] = 6709,
        [PotionEnum.Shield] = 6710,
        [PotionEnum.D6] = 6711,
        [PotionEnum.MassCurse] = 6712,
        [PotionEnum.MassIce] = 6713,
        [PotionEnum.MassPoison] = 6714,
        [PotionEnum.RainOfMirrors] = 6715
    };

    // --- Run Milestones (6800..6803) ---
    public const long FirstTileUpgradeLocationId = 6800;
    public const long FirstShopPurchaseLocationId = 6801;
    public const long FirstWarriorGambleLocationId = 6802;
    public const long FirstHeroAbilityUseLocationId = 6803;

    // --- Wave Room Locations (7000..7199) ---
    // Matches ISLAND_WAVE_COUNTS order in shogun_showdown/locations.py (total 25 waves per day).
    private static readonly int[] WaveBaseOffsets = { 0, 2, 4, 6, 9, 12, 15, 18, 21, 22, 23, 24 };
    public static readonly int[] IslandWaveCounts = { 2, 2, 2, 3, 3, 3, 3, 3, 1, 1, 1, 1 };

    public static long GetWaveLocationId(int apIslandIndex, int wave1Based)
    {
        return 7000 + WaveBaseOffsets[apIslandIndex] + (wave1Based - 1);
    }

    public static long GetWaveDayLocationId(int day, int apIslandIndex, int wave1Based)
    {
        return 7025 + ((day - 1) * 25) + WaveBaseOffsets[apIslandIndex] + (wave1Based - 1);
    }

    public static ShopId? ResolveShopId(string? technicalName)
    {
        if (string.IsNullOrEmpty(technicalName)) return null;
        string lower = technicalName.ToLowerInvariant();
        if (lower.Contains("moonlit") || lower.Contains("port")) return ShopId.MoonlitPort;
        if (lower.Contains("warring")) return ShopId.Warring;
        if (lower.Contains("guard")) return ShopId.Guarding;
        if (lower.Contains("dancer")) return ShopId.Dancer;
        if (lower.Contains("combo")) return ShopId.Combo;
        return null;
    }

    public static IEnumerable<long> GetAllScoutableShopLocationIds(bool includeShopUpgrades)
    {
        foreach (var id in MetaShopUnlockIdToLocationId.Values)
        {
            yield return id;
        }
        if (includeShopUpgrades)
        {
            for (long id = 6100; id <= 6115; id++)
            {
                yield return id;
            }
        }
    }
}
