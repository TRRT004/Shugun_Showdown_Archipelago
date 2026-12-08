# Shogun Showdown — Game Enums & IDs Reference

Extracted from `ShogunShowdown.Archipelago/libs/decompiled/Assembly-CSharp.cs` (primarily lines `46221–46803`, plus `HeroEnum`, `EnemyEnum`, and `PotionEnum`), with helper methods and UI/shop logic stripped out.

---

## Tiles (`TileEnums`)

```csharp
public enum AttackEnum
{
    Katana,
    Arrow,
    Spear,
    Bo,
    Lightning,
    Swirl,
    DragonPunch,
    GrapplingHook,
    TwinTessen,
    Trap,
    Bomb,
    Shield,
    Charge,
    BackCharge,
    ShadowDash,
    SmokeBomb,
    BackSmokeBomb,
    Nagiboku,
    Shuriken,
    Chakram,
    Curse,
    TurnAround,
    EarthImpale,
    Mirror,
    BackStrike,
    ShadowKama,
    Tetsubo,
    Kunai,
    Summon,
    BladeOfPatience,
    Dash,
    Crossbow,
    SwapToss,
    OriginOfSymmetry,
    Tanegashima,
    ShieldAllied,
    CorruptedBarrage,
    ScarStrike,
    SignatureMove,
    MeteorHammer,
    KiPush,
    Volley,
    Barricade,
    CopycatMirror,
    Maku,
    BackShadowDash,
    Sai,
    BlazingSuisei,
    Mon,
    Thorns,
    CorruptedWaveL2R,
    CorruptedWaveR2L,
    Hookblade,
    BossSwap,
    CorruptedExplosion,
    TaintedTriad,
    CorruptedPulse
}

public enum AttackEffectEnum
{
    None,
    Ice,
    DoubleStrike,
    Shockwave,
    Poison,
    PerfectStrike,
    Curse
}

public enum TileEffectEnum
{
    None,
    FreePlay
}

public enum TileUpgradeEnum
{
    None = 0,
    Attack_p1_Cooldown_p1 = 100,
    Attack_p1 = 101,
    Cooldown_m1 = 102,
    Cooldown_m2 = 103,
    Cooldown_m4_Attack_m1 = 104,
    Attack_p2_Cooldown_p3 = 105,
    Shockwave = 200,
    Ice = 201,
    Poison = 202,
    DoubleStrike = 203,
    PerfectStrike = 204,
    Curse = 205,
    FreePlay = 300,
    Sacrifice = 400,
    WarriorGamble = 401,
    UpgradeSlots_p1 = 500,
    UpgradeSlots_p1_Cooldown_m1 = 501
}
```

---

## Skills (`SkillEnums`)

```csharp
public enum SkillEnum
{
    BackStabber = 1001,
    UnfriendlyFire = 1003,
    Sniper = 1004,
    Mindfulness = 1005,
    Monomancer = 1006,
    CloseCombat = 1007,
    CentralDominion = 1008,
    OddCurse = 1009,
    ComboCoin = 2001,
    TripleComboHeal = 2002,
    ComboRecharge = 2003,
    ComboCurse = 2004,
    ComboDeal = 2005,
    KobushiCombo = 2006,
    ComboBoon = 2007,
    ChillingCombo = 2008,
    Healthy = 3001,
    Fortress = 3002,
    ReactiveShield = 3003,
    ShieldRetention = 3004,
    Karma = 3005,
    ChillingBlood = 3007,
    IronSkin = 3008,
    OverflowGuard = 3009,
    TwoWayMove = 4001,
    QuickRecovery = 4002,
    DamagingMove = 4003,
    DynamicBoost = 4005,
    CursingMove = 4006,
    ChikaraCrush = 4007,
    MamushiMove = 4008,
    TwoFacedDancer = 4009,
    FenghuangFeather = 5001,
    SeiryuScale = 5002,
    BigPockets = 9002,
    RogueRetail = 9003
}
```

---

## Pickups, Potions & Shop (`PickupEnums`, `PotionsManager`, `ShopStuff`)

```csharp
public enum PickupEnum
{
    Coin = 0,
    Edamame = 100,
    CoolUp = 101,
    Shield = 102,
    D6 = 103,
    MassCurse = 200,
    MassIce = 201,
    MassPoison = 202,
    RainOfMirrors = 204
}

public enum PotionEnum
{
    Edamame,
    CoolUp,
    MassIce,
    Shield,
    MassCurse,
    MassPoison,
    D6,
    RainOfMirrors
}

public enum CurrencyEnum
{
    coins,
    meta,
    hp,
    maxHP
}

public enum ShopItemTypeEnum
{
    skill = 0,
    consumable = 1,
    service = 2,
    shopUpgrade = 10,
    unlock = 11
}

public enum ShopServiceEnum
{
    reroll,
    heal,
    get5Coins,
    get10Coins
}
```

---

## Progression, Islands & Locations (`ProgressionEnums`)

```csharp
public enum HeroStamp
{
    shogunSlayer,
    totalOblitaration,
    swiftKiller,
    comboMaster,
    strategist
}

public enum HeroStampRank
{
    noRank,
    regular,
    ultimate
}

public enum IslandEnum
{
    green,
    brown,
    red,
    purple,
    white,
    gray,
    darkGreen,
    shogun
}

public enum LocationEnum
{
    Camp = 0,
    BambooGrove = 1,
    AncientBattleground = 10,
    WaterfallCaves = 11,
    PortCity = 12,
    TempleGate = 20,
    HotSprings = 21,
    Graveyard = 30,
    TheatreOfIllusions = 31,
    HideyoshiKeep = 40,
    NobunagaFortress = 50,
    IeyasuGarden = 60,
    ShogunCastle = 70,
    ShopGreen = 100,
    ShopBrown = 101,
    ShopRed = 102,
    ShopPurple = 103,
    ShopWhite = 104,
    ShopGray = 105,
    ShopDarkGreen = 106,
    ShopShogun = 107,
    Tutorial = 1000,
    Playground = 1001
}
```

---

## Unlocks & Mappings (`UnlocksID`)

```csharp
public enum UnlockType
{
    quest = 1000,
    tile = 2000,
    hero = 3000,
    skill = 4000,
    consumable = 5000
}

public enum UnlockID
{
    // Quests / Progression Milestones
    q_first_island_cleared = 1000,
    q_daimyo_1_defeated = 1001,
    q_daimyo_2_defeated = 1002,
    q_daimyo_3_defeated = 1003,
    q_second_island_cleared = 1004,
    q_shogun_defeated = 1010,
    q_shogun_day_2_defeated = 1302,
    q_shogun_day_3_defeated = 1303,
    q_shogun_day_4_defeated = 1304,
    q_shogun_day_5_defeated = 1305,
    q_shogun_day_6_defeated = 1306,
    q_shogun_day_7_defeated = 1307,
    q_unlock_everything = 1400,

    // Quests / Feats
    q_triple_combo = 1101,
    q_quadruple_combo = 1102,
    q_quintuple_combo = 1103,
    q_puppet_master = 1114,
    q_stingy = 1015,
    q_max_out_tile = 1016,
    q_blitz_deck = 1017,
    q_juggernaut_deck = 1018,
    q_sniper = 1019,
    q_trusty_weapons = 1020,
    q_colossal_attack = 1021,
    q_honorable_death = 1022,
    q_frugal_fighter = 1023,
    q_one_way_warrior = 1024,
    q_short_play = 1025,
    q_no_skills = 1026,

    // Quests / Stamps & Mastery
    q_swift_killer_hero_stamp = 1201,
    q_strategist_hero_stamp = 1202,
    q_combo_hero_stamp = 1203,
    q_obliteration_hero_stamp = 1204,
    q_all_stamps_for_hero = 1205,
    q_win_with_all_heroes = 1206,
    q_true_mastery = 1207,

    // Tiles
    t_katana = 2001,
    t_arrow = 2002,
    t_spear = 2003,
    t_swirl = 2004,
    t_charge = 2005,
    t_backCharge = 2006,
    t_shadowDash = 2007,
    t_shuriken = 2008,
    t_bo = 2009,
    t_lightning = 2010,
    t_curse = 2011,
    t_dragon_punch = 2012,
    t_grapplingHook = 2013,
    t_trap = 2015,
    t_smokeBomb = 2016,
    t_turnAround = 2017,
    t_earthImaple = 2018,
    t_mirror = 2019,
    t_backStrike = 2020,
    t_shadowKama = 2021,
    t_tetsubo = 2022,
    t_kunai = 2023,
    t_bladeOfPatience = 2024,
    t_dash = 2025,
    t_crossbow = 2026,
    t_swapToss = 2027,
    t_originOfSymmetry = 2028,
    t_tanegashima = 2029,
    t_scarStrike = 2030,
    t_signatureMove = 2031,
    t_meteorHammer = 2032,
    t_kiPush = 2033,
    t_twinTessen = 2034,
    t_backShadowDash = 2035,
    t_sai = 2036,
    t_blazingSuisei = 2037,
    t_mon = 2038,
    t_hookblade = 2039,
    t_nagiboku = 2040,
    t_chakram = 2041,
    t_backsmokebomb = 2042,
    t_thorns = 2043,

    // Heroes
    h_wanderer = 3001,
    h_ronin = 3002,
    h_shadow = 3003,
    h_jujitsuka = 3004,
    h_chainmaster = 3005,

    // Skills
    s_backstabber = 4101,
    s_dynamicboost = 4102,
    s_sniper = 4103,
    s_mindfulness = 4104,
    s_combocoin = 4105,
    s_comborecharge = 4106,
    s_triplecomboheal = 4107,
    s_combocurse = 4108,
    s_healthy = 4109,
    s_bigpockets = 4110,
    s_fortress = 4111,
    s_unfriendlyfire = 4112,
    s_reactiveshield = 4113,
    s_shieldretention = 4114,
    s_twowaymove = 4115,
    s_quickrecovery = 4116,
    s_damagingmove = 4117,
    s_combodeal = 4118,
    s_cursingmove = 4119,
    s_monomancer = 4120,
    s_karma = 4121,
    s_closecombat = 4122,
    s_centraldominion = 4123,
    s_kobushicombo = 4124,
    s_comboboon = 4125,
    s_chillingblood = 4126,
    s_ironskin = 4127,
    s_chikaracrush = 4128,
    s_mamushimove = 4129,
    s_twofaceddancer = 4130,
    s_chillingcombo = 4131,
    s_oddcurse = 4132,
    s_overflowguard = 4133,
    s_rogueretail = 4134,
    s_fenghuangfeather = 4135,
    s_seiryuscale = 4136
}
```

### `UnlocksID.ID` Mappings

```csharp
// tilesID (42 entries): UnlockID.t_* -> AttackEnum
[UnlockID.t_katana] = AttackEnum.Katana,
[UnlockID.t_tetsubo] = AttackEnum.Tetsubo,
[UnlockID.t_sai] = AttackEnum.Sai,
[UnlockID.t_bladeOfPatience] = AttackEnum.BladeOfPatience,
[UnlockID.t_hookblade] = AttackEnum.Hookblade,
[UnlockID.t_dragon_punch] = AttackEnum.DragonPunch,
[UnlockID.t_bo] = AttackEnum.Bo,
[UnlockID.t_backStrike] = AttackEnum.BackStrike,
[UnlockID.t_swirl] = AttackEnum.Swirl,
[UnlockID.t_twinTessen] = AttackEnum.TwinTessen,
[UnlockID.t_spear] = AttackEnum.Spear,
[UnlockID.t_shadowKama] = AttackEnum.ShadowKama,
[UnlockID.t_nagiboku] = AttackEnum.Nagiboku,
[UnlockID.t_earthImaple] = AttackEnum.EarthImpale,
[UnlockID.t_meteorHammer] = AttackEnum.MeteorHammer,
[UnlockID.t_blazingSuisei] = AttackEnum.BlazingSuisei,
[UnlockID.t_shuriken] = AttackEnum.Shuriken,
[UnlockID.t_arrow] = AttackEnum.Arrow,
[UnlockID.t_kunai] = AttackEnum.Kunai,
[UnlockID.t_mon] = AttackEnum.Mon,
[UnlockID.t_crossbow] = AttackEnum.Crossbow,
[UnlockID.t_grapplingHook] = AttackEnum.GrapplingHook,
[UnlockID.t_kiPush] = AttackEnum.KiPush,
[UnlockID.t_tanegashima] = AttackEnum.Tanegashima,
[UnlockID.t_chakram] = AttackEnum.Chakram,
[UnlockID.t_lightning] = AttackEnum.Lightning,
[UnlockID.t_scarStrike] = AttackEnum.ScarStrike,
[UnlockID.t_trap] = AttackEnum.Trap,
[UnlockID.t_thorns] = AttackEnum.Thorns,
[UnlockID.t_charge] = AttackEnum.Charge,
[UnlockID.t_shadowDash] = AttackEnum.ShadowDash,
[UnlockID.t_smokeBomb] = AttackEnum.SmokeBomb,
[UnlockID.t_backCharge] = AttackEnum.BackCharge,
[UnlockID.t_backShadowDash] = AttackEnum.BackShadowDash,
[UnlockID.t_backsmokebomb] = AttackEnum.BackSmokeBomb,
[UnlockID.t_curse] = AttackEnum.Curse,
[UnlockID.t_turnAround] = AttackEnum.TurnAround,
[UnlockID.t_signatureMove] = AttackEnum.SignatureMove,
[UnlockID.t_swapToss] = AttackEnum.SwapToss,
[UnlockID.t_dash] = AttackEnum.Dash,
[UnlockID.t_originOfSymmetry] = AttackEnum.OriginOfSymmetry,
[UnlockID.t_mirror] = AttackEnum.Mirror

// skillsID (36 entries): UnlockID.s_* -> Skill class
[UnlockID.s_bigpockets] = typeof(BigPocketsSkill),
[UnlockID.s_rogueretail] = typeof(RogueRetailSkill),
[UnlockID.s_backstabber] = typeof(BackStabberSkill),
[UnlockID.s_sniper] = typeof(SniperSkill),
[UnlockID.s_unfriendlyfire] = typeof(UnfriendlyFireSkill),
[UnlockID.s_mindfulness] = typeof(MindfulnessSkill),
[UnlockID.s_monomancer] = typeof(MonomancerSkill),
[UnlockID.s_closecombat] = typeof(CloseCombatSkill),
[UnlockID.s_centraldominion] = typeof(CentralDominionSkill),
[UnlockID.s_oddcurse] = typeof(OddCurseSkill),
[UnlockID.s_combocoin] = typeof(ComboCoinSkill),
[UnlockID.s_comborecharge] = typeof(ComboRechargeSkill),
[UnlockID.s_triplecomboheal] = typeof(TripleComboHealSkill),
[UnlockID.s_combocurse] = typeof(ComboCurseSkill),
[UnlockID.s_combodeal] = typeof(ComboDealSkill),
[UnlockID.s_kobushicombo] = typeof(KobushiComboSkill),
[UnlockID.s_comboboon] = typeof(ComboBoonSkill),
[UnlockID.s_chillingcombo] = typeof(ChillingComboSkill),
[UnlockID.s_healthy] = typeof(HealthySkill),
[UnlockID.s_fortress] = typeof(FortressSkill),
[UnlockID.s_reactiveshield] = typeof(ReactiveShieldSkill),
[UnlockID.s_shieldretention] = typeof(ShieldRetentionSkill),
[UnlockID.s_karma] = typeof(KarmaSkill),
[UnlockID.s_chillingblood] = typeof(ChillingBloodSkill),
[UnlockID.s_ironskin] = typeof(IronSkinSkill),
[UnlockID.s_overflowguard] = typeof(OverflowGuardSkill),
[UnlockID.s_twowaymove] = typeof(TwoWayMoveSkill),
[UnlockID.s_quickrecovery] = typeof(QuickRecoverySkill),
[UnlockID.s_damagingmove] = typeof(DamagingMoveSkill),
[UnlockID.s_dynamicboost] = typeof(DynamicBoostSkill),
[UnlockID.s_cursingmove] = typeof(CursingMoveSkill),
[UnlockID.s_chikaracrush] = typeof(ChikaraCrushSkill),
[UnlockID.s_mamushimove] = typeof(MamushiMoveSkill),
[UnlockID.s_twofaceddancer] = typeof(TwoFacedDancerSkill),
[UnlockID.s_fenghuangfeather] = typeof(FenghuangFeatherSkill),
[UnlockID.s_seiryuscale] = typeof(SeiryuScaleSkill)

// heroID (5 entries): UnlockID.h_* -> HeroEnum
[UnlockID.h_wanderer] = HeroEnum.Wanderer,
[UnlockID.h_ronin] = HeroEnum.Ronin,
[UnlockID.h_shadow] = HeroEnum.Shadow,
[UnlockID.h_jujitsuka] = HeroEnum.Jujitsuka,
[UnlockID.h_chainmaster] = HeroEnum.ChainMaster
```

---

## Heroes & Enemies (`AgentEnums`)

```csharp
public enum HeroEnum
{
    Wanderer,
    Ronin,
    Shadow,
    Jujitsuka,
    ChainMaster
}

public enum EnemyEnum
{
    Archer = 0,
    Charger = 1,
    Grappler = 2,
    Shinobi = 3,
    Guardian = 4,
    ShadowDasher = 5,
    YariMaster = 6,
    Summoner = 7,
    TwinTachi = 8,
    Ashigaru = 9,
    Dummy = 11,
    ShogunSummoner = 12,
    Shielder = 13,
    Sniper = 14,
    Barricade = 15,
    Strider = 16,
    BlightCharger = 17,
    Warden = 18,
    Kabukai = 19,
    Thorns = 20,
    Swapper = 21,
    CorruptedProgeny = 22,
    DaisukeBoss = 100,
    GenericBoss = 101,
    KowaBoss = 103,
    BaruBoss = 104,
    StatueBoss = 105,
    IeyasuBoss = 106,
    IwaoBoss = 108,
    NobunagaBoss = 109,
    HideyoshiBoss = 110,
    TwinMainBoss = 111,
    TwinSideBoss = 112,
    FumikoBoss = 113,
    SatoBoss = 114,
    ReiBoss = 115,
    ShogunPhase1Boss = 120,
    ShogunPhase2Boss = 121,
    CorruptedSoulBoss = 122
}
```
