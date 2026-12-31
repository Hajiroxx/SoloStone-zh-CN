using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SabberStoneCore.Enums;
using SabberStoneCore.Model;
using EngineCard = SabberStoneCore.Model.Card;

public static class LocalCardCatalog
{
    private const int V2PoolVersion = 2;
    public const int CurrentPoolVersion = V2PoolVersion;
    internal const int BonusPoolVersion = V2PoolVersion;
    public const string LegacyCatalogHash = "8ab20c076391d6604f4c10216035f2b1fd2670f4cfdd0024f2cb766648dfac82";
    public const string CurrentCatalogHash = "580afabfbfd1a29424af55c8b4f0974785710a9b184f634aac81a887a673e870";
    public const string LegacyPoolHash = "86153fd3ef37378239324d7523851af458457bbb01f42b2f31301dcce5192111";
    public const string CurrentPoolHash = "5c0f1b3a3c15a7aadf27338e8b14963a416ee1274524e1edc69ba383622d7950";
    public const string LegacyV4StarterHash = "4742616f7d3cc7d2cba7eeaf757130680e5b4c030c5fc1bcf0b46c9904fc599a";
    public const string SupplementalGeneratedHash = "d289f6a1cfb8a7bb2c885e052c62976e2953e5ae301134e4160c5de31c175e90";
    public const string ResearchManifestHash = "c21ae847be98695888a8de72877a98dd9aaa0491072a2fc41e226d83d5df34dd";

    private const string LegacyV4IdManifest =
        "CS1_112 CS1_129 CS1_130 CS2_004 CS2_022 CS2_023 CS2_024 CS2_026 CS2_027 CS2_028 CS2_029 CS2_031 CS2_032 CS2_033 CS2_087 CS2_088 CS2_089 CS2_091 CS2_092 CS2_093 CS2_094 CS2_097 CS2_106 CS2_108 CS2_112 CS2_114 CS2_117 CS2_179 CS2_181 CS2_182 CS2_200 CS2_203 CS2_222 CS2_234 CS2_235 CS2_236 DS1_055 EX1_005 EX1_007 EX1_012 EX1_015 EX1_016 EX1_019 EX1_066 EX1_091 EX1_096 EX1_110 EX1_249 EX1_279 EX1_284 EX1_298 EX1_335 EX1_354 EX1_355 EX1_360 EX1_362 EX1_366 EX1_371 EX1_382 EX1_391 EX1_400 EX1_402 EX1_407 EX1_410 EX1_411 EX1_414 EX1_556 EX1_561 EX1_591 EX1_603 EX1_606 EX1_608 EX1_619 EX1_621 EX1_622 NEW1_011 NEW1_012 NEW1_020 NEW1_021";

    private const string CurrentIdManifest =
        "CS1_042 CS1_069 CS1_112 CS1_113 CS1_129 CS1_130 CS2_003 CS2_004 CS2_022 CS2_023 CS2_024 CS2_025 CS2_026 CS2_027 CS2_028 CS2_029 CS2_031 CS2_032 CS2_033 CS2_087 CS2_088 CS2_089 CS2_091 CS2_092 CS2_093 CS2_094 CS2_097 CS2_103 CS2_104 CS2_105 CS2_106 CS2_108 CS2_112 CS2_114 CS2_117 CS2_118 CS2_119 CS2_120 CS2_121 CS2_122 CS2_124 CS2_125 CS2_127 CS2_131 CS2_141 CS2_142 CS2_146 CS2_147 CS2_150 CS2_151 CS2_155 CS2_161 CS2_162 CS2_168 CS2_169 CS2_171 CS2_172 CS2_173 CS2_179 CS2_181 CS2_182 CS2_186 CS2_187 CS2_188 CS2_189 CS2_196 CS2_197 CS2_200 CS2_201 CS2_203 CS2_213 CS2_221 CS2_222 CS2_226 CS2_227 CS2_231 CS2_234 CS2_235 CS2_236 DS1_055 EX1_001 EX1_002 EX1_004 EX1_005 EX1_006 EX1_007 EX1_008 EX1_009 EX1_010 EX1_011 EX1_012 EX1_014 EX1_015 EX1_016 EX1_017 EX1_019 EX1_020 EX1_021 EX1_023 EX1_025 EX1_028 EX1_029 EX1_032 EX1_033 EX1_043 EX1_044 EX1_045 EX1_046 EX1_048 EX1_049 EX1_055 EX1_057 EX1_058 EX1_059 EX1_066 EX1_067 EX1_076 EX1_080 EX1_082 EX1_083 EX1_084 EX1_085 EX1_089 EX1_091 EX1_093 EX1_095 EX1_096 EX1_097 EX1_100 EX1_102 EX1_103 EX1_105 EX1_110 EX1_116 EX1_130 EX1_132 EX1_136 EX1_162 EX1_170 EX1_179 EX1_184 EX1_186 EX1_187 EX1_190 EX1_192 EX1_249 EX1_274 EX1_275 EX1_277 EX1_279 EX1_283 EX1_284 EX1_287 EX1_289 EX1_294 EX1_298 EX1_332 EX1_334 EX1_335 EX1_339 EX1_341 EX1_345 EX1_350 EX1_354 EX1_355 EX1_360 EX1_362 EX1_363 EX1_365 EX1_366 EX1_371 EX1_379 EX1_382 EX1_383 EX1_384 EX1_390 EX1_391 EX1_392 EX1_393 EX1_396 EX1_398 EX1_399 EX1_400 EX1_402 EX1_405 EX1_407 EX1_408 EX1_409 EX1_410 EX1_411 EX1_412 EX1_414 EX1_506 EX1_507 EX1_508 EX1_509 EX1_556 EX1_557 EX1_558 EX1_559 EX1_560 EX1_561 EX1_562 EX1_563 EX1_564 EX1_572 EX1_582 EX1_583 EX1_584 EX1_586 EX1_590 EX1_591 EX1_593 EX1_594 EX1_595 EX1_597 EX1_603 EX1_604 EX1_606 EX1_607 EX1_608 EX1_612 EX1_616 EX1_619 EX1_621 EX1_622 EX1_623 EX1_624 EX1_625 EX1_626 NEW1_011 NEW1_012 NEW1_017 NEW1_018 NEW1_019 NEW1_020 NEW1_021 NEW1_022 NEW1_023 NEW1_024 NEW1_025 NEW1_026 NEW1_027 NEW1_029 NEW1_030 NEW1_036 NEW1_037 NEW1_038 NEW1_040 NEW1_041 tt_004 tt_010";

    private const string NewBasicIdManifest =
        "CS1_042 CS1_113 CS2_003 CS2_025 CS2_103 CS2_105 CS2_118 CS2_119 CS2_120 CS2_121 CS2_122 CS2_124 CS2_125 CS2_127 CS2_131 CS2_141 CS2_142 CS2_147 CS2_150 CS2_155 CS2_162 CS2_168 CS2_171 CS2_172 CS2_173 CS2_186 CS2_187 CS2_189 CS2_196 CS2_197 CS2_201 CS2_213 CS2_226 EX1_011 EX1_025 EX1_084 EX1_192 EX1_277 EX1_399 EX1_506 EX1_508 EX1_582 EX1_593";

    private const string LegacyPoolIdManifest =
        "CS1_129 CS2_028 CS2_031 CS2_117 CS2_181 CS2_203 EX1_005 EX1_007 EX1_012 EX1_016 EX1_091 EX1_096 EX1_110 EX1_249 EX1_279 EX1_284 EX1_298 EX1_335 EX1_354 EX1_355 EX1_362 EX1_366 EX1_382 EX1_391 EX1_402 EX1_407 EX1_410 EX1_411 EX1_414 EX1_556 EX1_561 EX1_591 EX1_603 EX1_608 EX1_619 EX1_621 NEW1_012 NEW1_020 NEW1_021";

    private const string LegacyV4StarterManifest =
        "CS1_112:2 CS1_130:2 CS2_004:2 CS2_022:2 CS2_023:2 CS2_024:2 CS2_026:2 CS2_027:2 CS2_029:2 CS2_032:2 CS2_033:2 CS2_087:2 CS2_088:2 CS2_089:2 CS2_091:2 CS2_092:2 CS2_093:2 CS2_094:2 CS2_097:2 CS2_106:2 CS2_108:2 CS2_112:2 CS2_114:2 CS2_179:2 CS2_181:2 CS2_182:2 CS2_200:2 CS2_222:2 CS2_234:2 CS2_235:2 CS2_236:2 DS1_055:2 EX1_007:2 EX1_015:2 EX1_019:2 EX1_066:2 EX1_091:2 EX1_284:2 EX1_335:2 EX1_360:2 EX1_371:2 EX1_400:2 EX1_402:2 EX1_556:2 EX1_603:2 EX1_606:2 EX1_608:2 EX1_622:2 NEW1_011:2 NEW1_012:2";

    private const string V2PoolIdManifest =
        "CS1_069 CS1_129 CS2_028 CS2_031 CS2_104 CS2_117 CS2_146 CS2_151 CS2_161 CS2_169 CS2_181 CS2_188 CS2_203 CS2_221 CS2_227 CS2_231 EX1_001 EX1_002 EX1_004 EX1_005 EX1_006 EX1_007 EX1_008 EX1_009 EX1_010 EX1_012 EX1_014 EX1_016 EX1_017 EX1_020 EX1_021 EX1_023 EX1_028 EX1_029 EX1_032 EX1_033 EX1_043 EX1_044 EX1_045 EX1_046 EX1_048 EX1_049 EX1_055 EX1_057 EX1_058 EX1_059 EX1_067 EX1_076 EX1_080 EX1_082 EX1_083 EX1_085 EX1_089 EX1_091 EX1_093 EX1_095 EX1_096 EX1_097 EX1_100 EX1_102 EX1_103 EX1_105 EX1_110 EX1_116 EX1_130 EX1_132 EX1_136 EX1_162 EX1_170 EX1_179 EX1_184 EX1_186 EX1_187 EX1_190 EX1_249 EX1_274 EX1_275 EX1_279 EX1_283 EX1_284 EX1_287 EX1_289 EX1_294 EX1_298 EX1_332 EX1_334 EX1_335 EX1_339 EX1_341 EX1_345 EX1_350 EX1_354 EX1_355 EX1_362 EX1_363 EX1_365 EX1_366 EX1_379 EX1_382 EX1_383 EX1_384 EX1_390 EX1_391 EX1_392 EX1_393 EX1_396 EX1_398 EX1_402 EX1_405 EX1_407 EX1_408 EX1_409 EX1_410 EX1_411 EX1_412 EX1_414 EX1_507 EX1_509 EX1_556 EX1_557 EX1_558 EX1_559 EX1_560 EX1_561 EX1_562 EX1_563 EX1_564 EX1_572 EX1_583 EX1_584 EX1_586 EX1_590 EX1_591 EX1_594 EX1_595 EX1_597 EX1_603 EX1_604 EX1_607 EX1_608 EX1_612 EX1_616 EX1_619 EX1_621 EX1_623 EX1_624 EX1_625 EX1_626 NEW1_012 NEW1_017 NEW1_018 NEW1_019 NEW1_020 NEW1_021 NEW1_022 NEW1_023 NEW1_024 NEW1_025 NEW1_026 NEW1_027 NEW1_029 NEW1_030 NEW1_036 NEW1_037 NEW1_038 NEW1_040 NEW1_041 tt_004 tt_010";

    private const string SupplementalIdManifest =
        "CS2_103e2 CS2_104e CS2_105e CS2_122e CS2_152 CS2_188o CS2_221e CS2_226e CS2_boar DREAM_01 DREAM_02 DREAM_03 DREAM_04 DREAM_05 DREAM_05e EX1_001e EX1_004e EX1_009e EX1_014t EX1_014te EX1_025t EX1_043e EX1_044e EX1_046e EX1_055o EX1_059e EX1_080o EX1_084e EX1_093e EX1_103e EX1_116t EX1_130a EX1_162o EX1_187e EX1_274e EX1_334e EX1_363e EX1_379e EX1_383t EX1_390e EX1_393e EX1_398t EX1_399e EX1_409e EX1_409t EX1_412e EX1_506a EX1_507e EX1_508o EX1_509e EX1_584e EX1_590e EX1_598 EX1_604o EX1_607e EX1_612o EX1_623e EX1_625t EX1_625t2 EX1_tk28 EX1_tk29 ICC_830p NEW1_017e NEW1_018e NEW1_024o NEW1_026t NEW1_027e NEW1_029t NEW1_036e NEW1_036e2 NEW1_037e NEW1_038o NEW1_040t tt_004o tt_010a";

    private const string LegacyGeneratedPublicIdManifest =
        "CS2_tk1 CS2_mirror CS2_101t EX1_110t skele21";

    public static readonly IReadOnlyList<string> NewBasicIds = Ids(NewBasicIdManifest);
    public static readonly IReadOnlyDictionary<string, int> LegacyV4Starter = Counts(LegacyV4StarterManifest);
    public static readonly IReadOnlyList<string> SupplementalGeneratedIds = Ids(SupplementalIdManifest);
    public static readonly IReadOnlyList<string> CardStateGeneratedIds = Ids(
#if ENGINE_SOURCE
        "TIME_046e TLC_450e GBL_999e CATA_489t CATA_489t2 JAIL_801t CATA_134t CATA_134t2 CATA_134t3 CATA_134e CATA_306t1 CATA_306t2 CATA_306e CATA_479t CATA_479t2 CATA_479t3 CATA_479e CATA_820t CATA_820t2 CATA_820e TIME_058e TIME_063e1 TIME_063e2 EDR_461t EDR_843a EDR_843b EDR_843t1 FIR_918t FIR_918e1 JAIL_803t TLC_253e TLC_253e1 TLC_253e2 JAIL_850e JAIL_850e2 JAIL_997e1 JAIL_997e3 EDR_416t EDR_416te EDR_979e EDR_979e2"
#else
        ""
#endif
    );
    public static readonly IReadOnlyList<string> LegacyGeneratedPublicIds = Ids(LegacyGeneratedPublicIdManifest);
    public static readonly IReadOnlyDictionary<string, string> QuarantineReasons = new ReadOnlyDictionary<string, string>(
        new Dictionary<string, string>(StringComparer.Ordinal) {
            { "EX1_180", "Unbounded random Mage spell generation outside audited catalog." },
            { "EX1_188", "Unbounded random Beast generation outside audited catalog." },
            { "EX1_189", "Unbounded random Legendary generation outside audited catalog." },
            { "EX1_577", "Generated Finkle Einhorn uses the native Pip Quickwit identity and assets." },
            { "EX1_614", "Illidan and Flame of Azzinoth use native Xavius and Xavian Satyr identities and assets." }
        });
    public static readonly IReadOnlyList<string> QuarantinedIds = Array.AsReadOnly(new[] { "EX1_180", "EX1_188", "EX1_189", "EX1_577", "EX1_614" });
    public static readonly IReadOnlyList<string> NativeAuditTags = Array.AsReadOnly(new[] {
        "COLLECTIBLE", "CARD_SET", "CLASS", "CARDTYPE", "RARITY", "CARDRACE", "ELITE", "FACTION",
        "COST", "ATK", "HEALTH", "DAMAGE", "DURABILITY", "SPELLPOWER", "AFFECTED_BY_SPELL_POWER", "BATTLECRY",
        "DEATHRATTLE", "SECRET", "TAUNT", "CHARGE", "RUSH", "DIVINE_SHIELD", "STEALTH", "WINDFURY", "POISONOUS",
        "FREEZE", "CANT_ATTACK", "CANT_BE_TARGETED_BY_SPELLS", "CANT_BE_TARGETED_BY_HERO_POWERS", "AURA",
        "ADJACENT_BUFF", "ENRAGED", "SILENCE", "DISCARD_CARDS", "COST_BLOOD", "COST_FROST", "COST_UNHOLY", "CORPSE_SPENDER"
    });
    public static readonly IReadOnlyList<string> NativeAuditReferencedTags = Array.AsReadOnly(new[] {
        "CHARGE", "COUNTER", "DIVINE_SHIELD", "FREEZE", "SECRET", "SILENCE", "SPELLPOWER", "TAUNT", "WINDFURY"
    });
    public static readonly IReadOnlyList<string> NativeAuditMetadataTags = Array.AsReadOnly(new[] {
        "CARD_SET", "FACTION", "AttackVisualType", "TRIGGER_VISUAL", "DevState", "TECH_LEVEL", "IS_BACON_POOL_MINION", "1429"
    });
    public static readonly IReadOnlyList<EngineCard> LegacyV4 = Resolve(LegacyV4IdManifest);
    public static readonly IReadOnlyList<EngineCard> Current = Resolve(CurrentIdManifest);
    public static readonly IReadOnlyList<EngineCard> Supported = Array.AsReadOnly(Current.Concat(LocalCoreProgression.AvailableCards).ToArray());
    internal static bool InActiveMeta(EngineCard card)
    {
#if ENGINE_SOURCE
        return OfflinePoolPolicy.Load().AllowsCard(card);
#else
        return card != null;
#endif
    }
    // #87: Standard deck legality. Active-meta sets (Core included) and listed extras; Basic, Classic and Hall of Fame are
    // Wild. InActiveMeta stays wider: it also decides what the collection may hold and show.
    internal static bool IsStandard(EngineCard card)
    {
#if ENGINE_SOURCE
        return OfflinePoolPolicy.Load().IsStandard(card);
#else
        return card != null;
#endif
    }
    internal static bool IsStandardId(string id)
    {
        if (id == null) return false;
        EngineCard card;
        try { card = Cards.FromId(id); } catch (KeyNotFoundException) { return false; }
        return IsStandard(card);
    }
    internal static bool IsStandardSet(int setId)
    {
#if ENGINE_SOURCE
        return OfflinePoolPolicy.Load().IsStandardSet(setId);
#else
        return true;
#endif
    }
    internal static bool IsUnreleasedMetaSet(int setId)
    {
#if ENGINE_SOURCE
        return OfflinePoolPolicy.Load().IsUnreleasedMetaSet(setId);
#else
        return false;
#endif
    }
    // Cards of a deck that a Standard deck may not hold, in deck order, each id once.
    internal static IReadOnlyList<string> NonStandardIds(IEnumerable<string> ids) =>
        Array.AsReadOnly((ids ?? Enumerable.Empty<string>()).Where(id => !IsStandardId(id)).Distinct(StringComparer.Ordinal).ToArray());
    // What V2 requires of a client: every collectible card a player or NPC can have in the active meta, and the pack pool.
    internal static IReadOnlyList<string> ActivePoolIds() => Array.AsReadOnly(Cards.All
        .Where(card => card.Implemented && card.Collectible && InActiveMeta(card)).Select(card => card.Id)
        .Concat(PackPool(CurrentPoolVersion).Select(card => card.Id))
        .Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToArray());
    internal static bool InActiveMetaSet(int setId)
    {
#if ENGINE_SOURCE
        return OfflinePoolPolicy.Load().AllowsSet(setId);
#else
        return true;
#endif
    }
#if ENGINE_SOURCE
    public static IReadOnlyList<string> PackEligibleSets => OfflinePoolPolicy.Load().PackEligibleSets;
    public static IReadOnlyList<string> ActiveMetaExtraCards => OfflinePoolPolicy.Load().ExtraCards;
    public static string ActiveMetaNewestSet => OfflinePoolPolicy.Load().NewestSet;
    public static bool InActiveMetaPack(EngineCard card) => OfflinePoolPolicy.Load().IsPackEligible(card);
#endif
    public static readonly IReadOnlyList<string> NewClassicIds = Array.AsReadOnly(Current
        .Where(card => card.Rarity != Rarity.FREE && LegacyV4.All(old => old.Id != card.Id))
        .Select(card => card.Id).ToArray());
    private static readonly IReadOnlyList<EngineCard> LegacyPool = Resolve(LegacyPoolIdManifest);
    private static readonly IReadOnlyList<EngineCard> V2Pool = Resolve(V2PoolIdManifest);

    static LocalCardCatalog()
    {
        if (LegacyV4.Count != 79 || LegacyV4Starter.Count != 50 || Current.Count != 252 || NewBasicIds.Count != 43 || NewClassicIds.Count != 130
            || LegacyPool.Count != 39 || V2Pool.Count != 169 || SupplementalGeneratedIds.Count != 75
            || LegacyGeneratedPublicIds.Count != 5)
            throw new InvalidOperationException("Local card manifest count mismatch.");
        if (Current.Select(card => card.Id).Distinct(StringComparer.Ordinal).Count() != Current.Count
            || Current.Any(card => !card.Collectible || !card.Implemented || card.Type == CardType.HERO
                || (card.Class != CardClass.MAGE && card.Class != CardClass.PALADIN && card.Class != CardClass.PRIEST
                    && card.Class != CardClass.WARRIOR && card.Class != CardClass.NEUTRAL)))
            throw new InvalidOperationException("Local card manifest contains an ineligible card.");
        if (LegacyV4Starter.Any(entry => entry.Value < 1 || entry.Value > 2 || LegacyV4.All(card => card.Id != entry.Key)))
            throw new InvalidOperationException("Legacy V4 starter manifest mismatch.");
        if (NewBasicIds.Any(id => {
            EngineCard card = Current.Single(candidate => candidate.Id == id);
            return card.Set != CardSet.CORE || card.Rarity != Rarity.FREE;
        }) || V2Pool.Any(card => card.Rarity == Rarity.FREE) || QuarantinedIds.Any(id => Current.Any(card => card.Id == id)))
            throw new InvalidOperationException("Local card policy manifest mismatch.");
        if (LegacyGeneratedPublicIds.Any(id => {
            EngineCard card = Cards.FromId(id);
            return card == null || card.Id != id || !card.Implemented || card.Collectible || card.Type != CardType.MINION
                || Current.Any(current => current.Id == id) || SupplementalGeneratedIds.Contains(id);
        })) throw new InvalidOperationException("Legacy generated public audit manifest mismatch.");
    }

    // Client tags 1413 (deck-rule copy identity), then 858 (counterpart DBF ID).
    internal static string CopyGroup(string id) => LocalCoreProgression.ById.TryGetValue(id, out var card) ? card.CopyGroup : id;

    // Deck rules also count rotated Core and expansion reprints whose IDs are absent from the current unlock schedule.
    // Keep progression keys stable because they are persisted in achievement records.
#if ENGINE_SOURCE
    private static readonly Lazy<Dictionary<string, int>> DeckIdentities = new Lazy<Dictionary<string, int>>(() =>
        Cards.All.Where(card => card.Collectible && !card.Id.StartsWith("VAN_", StringComparison.Ordinal))
            .ToDictionary(card => card.Id, card => card.Identity, StringComparer.Ordinal));
#endif
    internal static string DeckCopyGroup(string id)
    {
#if ENGINE_SOURCE
        if (id != null && DeckIdentities.Value.TryGetValue(id, out int identity))
            return Cards.FromAssetId(identity).Id;
#endif
        return id == null ? null : CopyGroup(id);
    }

    internal static bool IsCore(string id) => id != null && (id.StartsWith("CORE_", StringComparison.OrdinalIgnoreCase)
        || LocalCoreProgression.ById.ContainsKey(id));
    internal static bool WithinCopyLimits(IEnumerable<string> ids) => ids.GroupBy(DeckCopyGroup, StringComparer.Ordinal)
        .All(group => group.Count() <= group.Min(id => LocalCoreProgression.ById.TryGetValue(id, out var core)
            ? core.Copies : (Cards.FromId(id).Rarity == Rarity.LEGENDARY ? 1 : 2)));

    private static readonly HashSet<string> historicalBonusCardIds =
        new HashSet<string>(Ids(V2PoolIdManifest), StringComparer.Ordinal);

    internal static bool IsHistoricalBonusCard(string id) => historicalBonusCardIds.Contains(id);

    public static IReadOnlyList<EngineCard> PackPool(int version)
    {
        if (version == 1) return LegacyPool;
        if (version == V2PoolVersion) return V2Pool;
        throw new ArgumentOutOfRangeException(nameof(version), "Unknown local pack pool version.");
    }

    private static IReadOnlyList<string> Ids(string manifest) => Array.AsReadOnly(manifest.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));

    private static IReadOnlyDictionary<string, int> Counts(string manifest)
    {
        var result = new SortedDictionary<string, int>(StringComparer.Ordinal);
        foreach (string item in Ids(manifest))
        {
            int separator = item.LastIndexOf(':');
            if (separator <= 0 || !int.TryParse(item.Substring(separator + 1), out int count)
                || result.ContainsKey(item.Substring(0, separator)))
                throw new InvalidOperationException("Invalid count manifest entry: " + item);
            result.Add(item.Substring(0, separator), count);
        }
        return new ReadOnlyDictionary<string, int>(result);
    }

    private static IReadOnlyList<EngineCard> Resolve(string manifest)
    {
        var cards = Ids(manifest).Select(id => Cards.FromId(id)
            ?? throw new InvalidOperationException("Unknown local card " + id)).ToList();
        if (!cards.Select(card => card.Id).SequenceEqual(cards.Select(card => card.Id).OrderBy(id => id, StringComparer.Ordinal)))
            throw new InvalidOperationException("Local card manifest is not ordinally ordered.");
        return new ReadOnlyCollection<EngineCard>(cards);
    }
}

internal sealed class CoreUnlock
{
    internal readonly string Id, Name, Hero, CopyGroup;
    internal readonly int Threshold, Copies;
    internal CoreUnlock(string id, string name, string hero, int threshold, int copies, string copyGroup = null)
    { Id = id; Name = name; Hero = hero; Threshold = threshold; Copies = copies;
        CopyGroup = copyGroup ?? id; }
}

internal static class LocalCoreProgression
{
    // BEGIN GENERATED CORE UNLOCKS
    internal const int NeutralBaseCombinedLevel = 4;
    internal const int ScheduleVersion = 9;
    internal static readonly string[] Heroes = { "HERO_08", "HERO_04", "HERO_09", "HERO_01", "HERO_06", "HERO_05", "HERO_03", "HERO_02", "HERO_07", "HERO_10", "HERO_11" };
    internal static readonly int[] LevelThresholds = { 0, 40, 90, 160, 250, 360, 490, 640, 810, 1000, 1300, 1610, 1930, 2250, 2580, 2920, 3260, 3610, 3970, 4340, 4720, 5100, 5490, 5890, 6290, 6700, 7120, 7550, 7990, 8430, 8880, 9340, 9800, 10270, 10750, 11240, 11740, 12240, 12750, 13270, 13790, 14320, 14860, 15410, 15970, 16530, 17100, 17680, 18260, 18850, 19450, 20060, 20680, 21300, 21930, 22570, 23210, 23860, 24520, 25190 };
    internal const int WinXp = 100, LossXp = 60, TieXp = 60, ConcededXp = 0, AbandonedXp = 0;
    internal static readonly CoreUnlock[] Unlocks = {
        new CoreUnlock("CORE_DRG_107", "紫罗兰魔翼鸦", "HERO_08", 1, 2, "DRG_107"),
        new CoreUnlock("CORE_SW_108", "初始之火", "HERO_08", 1, 2, "SW_108"),
        new CoreUnlock("CORE_CS2_024", "寒冰箭", "HERO_08", 1, 2, "CS2_024"),
        new CoreUnlock("CORE_BAR_541", "符文宝珠", "HERO_08", 1, 2, "BAR_541"),
        new CoreUnlock("CORE_CS2_023", "奥术智慧", "HERO_08", 1, 2, "CS2_023"),
        new CoreUnlock("CORE_EX1_289", "寒冰护体", "HERO_08", 1, 2, "EX1_289"),
        new CoreUnlock("CORE_BAR_812", "绿洲盟军", "HERO_08", 1, 2, "BAR_812"),
        new CoreUnlock("CORE_EDR_001", "呓语魔橱", "HERO_08", 1, 2, "EDR_001"),
        new CoreUnlock("CORE_EX1_287", "法术反制", "HERO_08", 2, 2, "EX1_287"),
        new CoreUnlock("CORE_LOOT_101", "爆炸符文", "HERO_08", 3, 2, "LOOT_101"),
        new CoreUnlock("CORE_CS2_029", "火球术", "HERO_08", 1, 2, "CS2_029"),
        new CoreUnlock("CORE_CS2_028", "暴风雪", "HERO_08", 4, 2, "CS2_028"),
        new CoreUnlock("CORE_BT_072", "深度冻结", "HERO_08", 5, 2, "BT_072"),
        new CoreUnlock("CORE_BOT_256", "星术师", "HERO_08", 6, 2, "BOT_256"),
        new CoreUnlock("CORE_CS2_032", "烈焰风暴", "HERO_08", 7, 2, "CS2_032"),
        new CoreUnlock("CORE_DAL_575", "卡德加", "HERO_08", 8, 1, "DAL_575"),
        new CoreUnlock("CORE_EX1_559", "大法师安东尼达斯", "HERO_08", 10, 1, "EX1_559"),
        new CoreUnlock("CORE_ICC_038", "正义保护者", "HERO_04", 1, 2, "ICC_038"),
        new CoreUnlock("CORE_EX1_362", "银色保卫者", "HERO_04", 1, 2, "EX1_362"),
        new CoreUnlock("CORE_TRL_307", "圣光闪现", "HERO_04", 1, 2, "TRL_307"),
        new CoreUnlock("CORE_CFM_753", "污手街供货商", "HERO_04", 1, 2, "CFM_753"),
        new CoreUnlock("CORE_BT_292", "阿达尔之手", "HERO_04", 1, 2, "BT_292"),
        new CoreUnlock("TTN_851", "抗性光环", "HERO_04", 1, 2, "TTN_851"),
        new CoreUnlock("CORE_ONY_022", "武装教士", "HERO_04", 2, 2, "ONY_022"),
        new CoreUnlock("CORE_EX1_619", "生而平等", "HERO_04", 3, 2, "EX1_619"),
        new CoreUnlock("CORE_CS2_093", "奉献", "HERO_04", 1, 2, "CS2_093"),
        new CoreUnlock("CORE_CS2_094", "愤怒之锤", "HERO_04", 1, 2, "CS2_094"),
        new CoreUnlock("CORE_KAR_077", "银月城传送门", "HERO_04", 1, 2, "KAR_077"),
        new CoreUnlock("CORE_GVG_061", "作战动员", "HERO_04", 4, 2, "GVG_061"),
        new CoreUnlock("CORE_GVG_059", "齿轮光锤", "HERO_04", 5, 2, "GVG_059"),
        new CoreUnlock("CORE_KAR_057", "象牙骑士", "HERO_04", 6, 2, "KAR_057"),
        new CoreUnlock("CORE_BAR_878", "战地医师老兵", "HERO_04", 7, 2, "BAR_878"),
        new CoreUnlock("CORE_UNG_952", "剑龙骑术", "HERO_04", 8, 2, "UNG_952"),
        new CoreUnlock("CORE_TSC_076", "永存石中", "HERO_04", 1, 2, "TSC_076"),
        new CoreUnlock("CORE_SW_047", "大领主弗塔根", "HERO_04", 9, 1, "SW_047"),
        new CoreUnlock("CORE_EX1_383", "提里奥·弗丁", "HERO_04", 10, 1, "EX1_383"),
        new CoreUnlock("CORE_RLK_814", "异教水晶工匠", "HERO_09", 1, 2, "RLK_814"),
        new CoreUnlock("CORE_AT_055", "快速治疗", "HERO_09", 1, 2, "AT_055"),
        new CoreUnlock("CORE_CS1_130", "神圣惩击", "HERO_09", 1, 2, "CS1_130"),
        new CoreUnlock("CORE_CS2_004", "真言术：盾", "HERO_09", 1, 2, "CS2_004"),
        new CoreUnlock("CORE_EX1_193", "心灵咒术师", "HERO_09", 1, 2, "EX1_193"),
        new CoreUnlock("CORE_ICC_210", "暗影升腾者", "HERO_09", 1, 2, "ICC_210"),
        new CoreUnlock("CORE_BAR_311", "噬灵疫病", "HERO_09", 1, 2, "BAR_311"),
        new CoreUnlock("CORE_CS1_112", "神圣新星", "HERO_09", 1, 2, "CS1_112"),
        new CoreUnlock("CORE_SW_442", "虚空碎片", "HERO_09", 1, 2, "SW_442"),
        new CoreUnlock("CORE_CFM_604", "强效治疗药水", "HERO_09", 2, 2, "CFM_604"),
        new CoreUnlock("CORE_EX1_197", "暗言术：毁", "HERO_09", 3, 2, "EX1_197"),
        new CoreUnlock("CORE_BAR_313", "安瑟祭司", "HERO_09", 4, 2, "BAR_313"),
        new CoreUnlock("CORE_SCH_512", "通窍", "HERO_09", 5, 2, "SCH_512"),
        new CoreUnlock("CORE_BAR_310", "光沐元素", "HERO_09", 6, 2, "BAR_310"),
        new CoreUnlock("CORE_ICC_214", "黑曜石雕像", "HERO_09", 7, 2, "ICC_214"),
        new CoreUnlock("CORE_CATA_002", "佳莉娅·米奈希尔", "HERO_09", 8, 1, "CORE_CATA_002"),
        new CoreUnlock("CORE_EX1_198", "娜塔莉·塞林", "HERO_09", 10, 1, "EX1_198"),
        new CoreUnlock("CORE_CS2_108", "斩杀", "HERO_01", 1, 2, "CS2_108"),
        new CoreUnlock("CORE_WON_350", "盛气凌人", "HERO_01", 1, 2, "WON_350"),
        new CoreUnlock("CORE_DRG_024", "空中悍匪", "HERO_01", 1, 2, "DRG_024"),
        new CoreUnlock("CORE_EX1_391", "猛击", "HERO_01", 1, 2, "EX1_391"),
        new CoreUnlock("CORE_REV_990", "赤红深渊", "HERO_01", 2, 2, "REV_990"),
        new CoreUnlock("CORE_AT_064", "怒袭", "HERO_01", 1, 2, "AT_064"),
        new CoreUnlock("CORE_EX1_606", "盾牌格挡", "HERO_01", 1, 2, "EX1_606"),
        new CoreUnlock("CORE_LOOT_044", "铁刃护手", "HERO_01", 3, 2, "LOOT_044"),
        new CoreUnlock("CORE_NX2_028", "钩拳-3000型", "HERO_01", 1, 2, "NX2_028"),
        new CoreUnlock("CORE_OG_149", "暴虐食尸鬼", "HERO_01", 1, 2, "OG_149"),
        new CoreUnlock("CORE_EX1_604", "暴乱狂战士", "HERO_01", 5, 2, "EX1_604"),
        new CoreUnlock("CORE_BT_120", "战槌挑战者", "HERO_01", 6, 2, "BT_120"),
        new CoreUnlock("CORE_OG_218", "血蹄勇士", "HERO_01", 1, 2, "OG_218"),
        new CoreUnlock("CORE_WW_329", "机甲爆王", "HERO_01", 1, 2, "WW_329"),
        new CoreUnlock("CORE_WON_337", "铁炉堡传送门", "HERO_01", 1, 2, "WON_337"),
        new CoreUnlock("CORE_BT_781", "埃辛诺斯壁垒", "HERO_01", 8, 1, "BT_781"),
        new CoreUnlock("CORE_EX1_414", "格罗玛什·地狱咆哮", "HERO_01", 10, 1, "EX1_414"),
        new CoreUnlock("CORE_EX1_169", "激活", "HERO_06", 2, 2, "EX1_169"),
        new CoreUnlock("CORE_AT_037", "活体根须", "HERO_06", 1, 2, "AT_037"),
        new CoreUnlock("Core_LOE_115", "乌鸦神像", "HERO_06", 1, 2, "LOE_115"),
        new CoreUnlock("CORE_SW_439", "活泼的松鼠", "HERO_06", 3, 2, "SW_439"),
        new CoreUnlock("CORE_EX1_160", "野性之力", "HERO_06", 1, 2, "EX1_160"),
        new CoreUnlock("CORE_TRL_240", "野蛮先锋", "HERO_06", 1, 2, "TRL_240"),
        new CoreUnlock("CORE_EX1_154", "愤怒", "HERO_06", 1, 2, "EX1_154"),
        new CoreUnlock("CORE_CS2_009", "野性印记", "HERO_06", 4, 2, "CS2_009"),
        new CoreUnlock("CORE_ULD_133", "水晶商人", "HERO_06", 5, 2, "ULD_133"),
        new CoreUnlock("CORE_OG_047", "野性之怒", "HERO_06", 1, 2, "OG_047"),
        new CoreUnlock("CORE_LOOT_309", "橡树的召唤", "HERO_06", 1, 2, "LOOT_309"),
        new CoreUnlock("CORE_TSC_650", "划水好友", "HERO_06", 1, 2, "TSC_650"),
        new CoreUnlock("CORE_ONY_018", "暴烈枭兽", "HERO_06", 6, 2, "ONY_018"),
        new CoreUnlock("CORE_SW_429", "紧壳商品", "HERO_06", 1, 2, "SW_429"),
        new CoreUnlock("CORE_RLK_657", "地底虫王", "HERO_06", 7, 2, "RLK_657"),
        new CoreUnlock("CORE_OG_044", "范达尔·鹿盔", "HERO_06", 8, 1, "OG_044"),
        new CoreUnlock("CORE_CATA_006", "奥尔法", "HERO_06", 10, 1, "CORE_CATA_006"),
        new CoreUnlock("CORE_UNG_912", "宝石鹦鹉", "HERO_05", 1, 2, "UNG_912"),
        new CoreUnlock("CORE_BAR_801", "击伤猎物", "HERO_05", 1, 2, "BAR_801"),
        new CoreUnlock("CORE_DS1_185", "奥术射击", "HERO_05", 2, 2, "DS1_185"),
        new CoreUnlock("CORE_DS1_184", "追踪术", "HERO_05", 3, 2, "DS1_184"),
        new CoreUnlock("CORE_EX1_610", "爆炸陷阱", "HERO_05", 1, 2, "EX1_610"),
        new CoreUnlock("CORE_EX1_611", "冰冻陷阱", "HERO_05", 1, 2, "EX1_611"),
        new CoreUnlock("CORE_TRL_111", "猎头者之斧", "HERO_05", 1, 2, "TRL_111"),
        new CoreUnlock("CORE_ULD_152", "压感陷阱", "HERO_05", 1, 2, "ULD_152"),
        new CoreUnlock("CORE_BRM_013", "快速射击", "HERO_05", 1, 2, "BRM_013"),
        new CoreUnlock("CORE_GIL_577", "捕鼠陷阱", "HERO_05", 4, 2, "GIL_577"),
        new CoreUnlock("CORE_NEW1_031", "动物伙伴", "HERO_05", 1, 2, "NEW1_031"),
        new CoreUnlock("CORE_AT_062", "天降蛛群", "HERO_05", 5, 2, "AT_062"),
        new CoreUnlock("CORE_BT_201", "强能箭猪", "HERO_05", 6, 2, "BT_201"),
        new CoreUnlock("CORE_AV_337", "山岭野熊", "HERO_05", 1, 2, "AV_337"),
        new CoreUnlock("CORE_OG_211", "兽群呼唤", "HERO_05", 7, 2, "OG_211"),
        new CoreUnlock("CORE_DRG_256", "灭龙弩炮", "HERO_05", 8, 1, "DRG_256"),
        new CoreUnlock("CORE_TRL_900", "哈尔拉兹，山猫之神", "HERO_05", 10, 1, "TRL_900"),
        new CoreUnlock("CORE_CS2_072", "背刺", "HERO_03", 1, 2, "CS2_072"),
        new CoreUnlock("CORE_EX1_145", "伺机待发", "HERO_03", 2, 2, "EX1_145"),
        new CoreUnlock("CORE_CS2_074", "致命药膏", "HERO_03", 1, 2, "CS2_074"),
        new CoreUnlock("CORE_BT_701", "间谍女郎", "HERO_03", 1, 2, "BT_701"),
        new CoreUnlock("CORE_KAR_069", "吹嘘海盗", "HERO_03", 1, 2, "KAR_069"),
        new CoreUnlock("CORE_EX1_131", "迪菲亚头目", "HERO_03", 1, 2, "EX1_131"),
        new CoreUnlock("CORE_EX1_129", "刀扇", "HERO_03", 1, 2, "EX1_129"),
        new CoreUnlock("CORE_DMF_511", "狐人老千", "HERO_03", 1, 2, "DMF_511"),
        new CoreUnlock("CORE_TID_931", "头等大奖", "HERO_03", 1, 2, "TID_931"),
        new CoreUnlock("CORE_EX1_278", "毒刃", "HERO_03", 1, 2, "EX1_278"),
        new CoreUnlock("CORE_EX1_134", "军情七处特工", "HERO_03", 3, 2, "EX1_134"),
        new CoreUnlock("CORE_CS2_076", "刺杀", "HERO_03", 1, 2, "CS2_076"),
        new CoreUnlock("CORE_ULD_280", "沙赫柯特工兵", "HERO_03", 5, 2, "ULD_280"),
        new CoreUnlock("CORE_DAL_720", "摇摆矿锄", "HERO_03", 6, 2, "DAL_720"),
        new CoreUnlock("CORE_BOT_576", "疯狂的药剂师", "HERO_03", 1, 2, "BOT_576"),
        new CoreUnlock("CORE_RLK_567", "殒命暗影", "HERO_03", 8, 1, "RLK_567"),
        new CoreUnlock("CORE_CFM_781", "收集者沙库尔", "HERO_03", 10, 1, "CFM_781"),
        new CoreUnlock("CORE_GIL_531", "女巫的学徒", "HERO_02", 1, 2, "GIL_531"),
        new CoreUnlock("CORE_EX1_238", "闪电箭", "HERO_02", 1, 2, "EX1_238"),
        new CoreUnlock("CS3_007", "电击学徒", "HERO_02", 1, 2, "CS3_007"),
        new CoreUnlock("CORE_WC_042", "哀嚎蒸汽", "HERO_02", 1, 2, "WC_042"),
        new CoreUnlock("CORE_GIL_836", "炽焰祈咒", "HERO_02", 1, 2, "GIL_836"),
        new CoreUnlock("CORE_BOT_451", "流电爆裂", "HERO_02", 2, 2, "BOT_451"),
        new CoreUnlock("CORE_AT_052", "图腾魔像", "HERO_02", 1, 2, "AT_052"),
        new CoreUnlock("CORE_LOOT_373", "治疗之雨", "HERO_02", 1, 2, "LOOT_373"),
        new CoreUnlock("CORE_EX1_246", "妖术", "HERO_02", 1, 2, "EX1_246"),
        new CoreUnlock("CORE_EX1_259", "闪电风暴", "HERO_02", 3, 2, "EX1_259"),
        new CoreUnlock("CORE_CS2_053", "视界术", "HERO_02", 4, 2, "CS2_053"),
        new CoreUnlock("CORE_EX1_250", "土元素", "HERO_02", 5, 2, "EX1_250"),
        new CoreUnlock("CORE_OG_031", "暮光神锤", "HERO_02", 6, 2, "OG_031"),
        new CoreUnlock("CORE_CS2_042", "火元素", "HERO_02", 1, 2, "CS2_042"),
        new CoreUnlock("CORE_AV_107", "冰川急冻", "HERO_02", 7, 2, "AV_107"),
        new CoreUnlock("CORE_CATA_004", "雷加尔·大地之怒", "HERO_02", 8, 1, "CORE_CATA_004"),
        new CoreUnlock("CORE_TRL_345", "卡格瓦，青蛙之神", "HERO_02", 10, 1, "TRL_345"),
        new CoreUnlock("CORE_YOD_026", "邪魔仆从", "HERO_07", 1, 2, "YOD_026"),
        new CoreUnlock("CORE_EX1_319", "烈焰小鬼", "HERO_07", 1, 2, "EX1_319"),
        new CoreUnlock("CORE_EX1_302", "死亡缠绕", "HERO_07", 1, 2, "EX1_302"),
        new CoreUnlock("CORE_BOT_222", "灵魂炸弹", "HERO_07", 1, 2, "BOT_222"),
        new CoreUnlock("CORE_WON_096", "黑市摊贩", "HERO_07", 1, 2, "WON_096"),
        new CoreUnlock("CORE_ICC_055", "吸取灵魂", "HERO_07", 1, 2, "ICC_055"),
        new CoreUnlock("CORE_LOOT_013", "粗俗的矮劣魔", "HERO_07", 1, 2, "LOOT_013"),
        new CoreUnlock("CORE_ICC_407", "侏儒吸血鬼", "HERO_07", 2, 2, "ICC_407"),
        new CoreUnlock("CORE_CS2_062", "地狱烈焰", "HERO_07", 1, 2, "CS2_062"),
        new CoreUnlock("CORE_SW_088", "恶魔来袭", "HERO_07", 1, 2, "SW_088"),
        new CoreUnlock("CORE_EX1_309", "灵魂虹吸", "HERO_07", 3, 2, "EX1_309"),
        new CoreUnlock("CORE_EX1_310", "末日守卫", "HERO_07", 4, 2, "EX1_310"),
        new CoreUnlock("CORE_ULD_165", "裂隙屠夫", "HERO_07", 5, 2, "ULD_165"),
        new CoreUnlock("CORE_EX1_312", "扭曲虚空", "HERO_07", 6, 2, "EX1_312"),
        new CoreUnlock("CORE_LOOT_368", "虚空领主", "HERO_07", 7, 2, "LOOT_368"),
        new CoreUnlock("CORE_SCH_181", "高阶女巫维洛", "HERO_07", 8, 1, "SCH_181"),
        new CoreUnlock("CORE_EX1_323", "加拉克苏斯大王", "HERO_07", 10, 1, "EX1_323"),
        new CoreUnlock("CORE_BT_351", "战斗邪犬", "HERO_10", 1, 2, "BT_351"),
        new CoreUnlock("CORE_BT_480", "火色魔印奔行者", "HERO_10", 1, 2, "BT_480"),
        new CoreUnlock("CORE_YOP_001", "伊利达雷研习", "HERO_10", 1, 2, "YOP_001"),
        new CoreUnlock("CORE_BT_035", "混乱打击", "HERO_10", 1, 2, "BT_035"),
        new CoreUnlock("CORE_BT_321", "虚无行者", "HERO_10", 1, 2, "BT_321"),
        new CoreUnlock("CORE_BT_491", "幽灵视觉", "HERO_10", 1, 2, "BT_491"),
        new CoreUnlock("CORE_BT_921", "奥达奇战刃", "HERO_10", 1, 2, "BT_921"),
        new CoreUnlock("CORE_WC_701", "邪能响尾蛇", "HERO_10", 1, 2, "WC_701"),
        new CoreUnlock("CORE_BT_801", "眼棱", "HERO_10", 2, 2, "BT_801"),
        new CoreUnlock("CORE_TTN_843", "艾瑞达欺诈者", "HERO_10", 1, 2, "TTN_843"),
        new CoreUnlock("CORE_BT_416", "暴怒邪吼者", "HERO_10", 3, 2, "BT_416"),
        new CoreUnlock("CORE_BT_510", "怒刺蛮兵", "HERO_10", 4, 2, "BT_510"),
        new CoreUnlock("CORE_BT_493", "愤怒的女祭司", "HERO_10", 5, 2, "BT_493"),
        new CoreUnlock("CORE_TTN_866", "神秘恐魔", "HERO_10", 6, 2, "TTN_866"),
        new CoreUnlock("CS3_020", "伊利达雷审判官", "HERO_10", 7, 2, "CS3_020"),
        new CoreUnlock("CORE_BT_187", "凯恩·日怒", "HERO_10", 8, 1, "BT_187"),
        new CoreUnlock("CORE_CATA_001", "提克迪奥斯", "HERO_10", 10, 1, "CORE_CATA_001"),
        new CoreUnlock("RLK_503", "扛包收尸人", "HERO_11", 1, 2, "RLK_503"),
        new CoreUnlock("RLK_958", "骷髅帮手", "HERO_11", 1, 2, "RLK_958"),
        new CoreUnlock("RLK_061", "战场通灵师", "HERO_11", 1, 2, "RLK_061"),
        new CoreUnlock("CORE_CATA_009", "死亡脚步", "HERO_11", 1, 2, "CORE_CATA_009"),
        new CoreUnlock("RLK_025", "冰霜打击", "HERO_11", 1, 2, "RLK_025"),
        new CoreUnlock("RLK_511", "寒冬先锋", "HERO_11", 1, 2, "RLK_511"),
        new CoreUnlock("CORE_RLK_116", "死灵殡葬师", "HERO_11", 1, 2, "RLK_116"),
        new CoreUnlock("CORE_RLK_712", "活力分流", "HERO_11", 2, 2, "RLK_712"),
        new CoreUnlock("CORE_RLK_083", "死亡寒冰", "HERO_11", 2, 2, "RLK_083"),
        new CoreUnlock("CORE_RLK_066", "鲜血魔术师", "HERO_11", 3, 2, "RLK_066"),
        new CoreUnlock("CORE_EDR_002", "毒性吐息", "HERO_11", 3, 2, "CORE_EDR_002"),
        new CoreUnlock("CORE_RLK_121", "死亡侍僧", "HERO_11", 1, 2, "RLK_121"),
        new CoreUnlock("CORE_RLK_087", "窒息", "HERO_11", 1, 2, "RLK_087"),
        new CoreUnlock("RLK_708", "堕寒男爵", "HERO_11", 1, 2, "RLK_708"),
        new CoreUnlock("RLK_048", "反魔法护罩", "HERO_11", 4, 2, "RLK_048"),
        new CoreUnlock("CORE_ETC_523", "死亡金属骑士", "HERO_11", 4, 2, "ETC_523"),
        new CoreUnlock("CORE_WW_374", "凉心农场", "HERO_11", 5, 2, "WW_374"),
        new CoreUnlock("RLK_024", "灵界打击", "HERO_11", 1, 2, "RLK_024"),
        new CoreUnlock("CORE_RLK_745", "恶毒恐魔", "HERO_11", 1, 2, "RLK_745"),
        new CoreUnlock("CORE_RLK_062", "蛛魔护群守卫", "HERO_11", 1, 2, "RLK_062"),
        new CoreUnlock("RLK_709", "冷酷严冬", "HERO_11", 1, 2, "RLK_709"),
        new CoreUnlock("CORE_CATA_007", "吞噬", "HERO_11", 5, 2, "CORE_CATA_007"),
        new CoreUnlock("CORE_RLK_118", "坟墓守卫", "HERO_11", 6, 2, "RLK_118"),
        new CoreUnlock("RLK_707", "墓地之力", "HERO_11", 6, 2, "RLK_707"),
        new CoreUnlock("RLK_060", "亡者大军", "HERO_11", 1, 2, "RLK_060"),
        new CoreUnlock("RLK_067", "堕落的灰烬使者", "HERO_11", 1, 2, "RLK_067"),
        new CoreUnlock("RLK_720", "侏儒嚼嚼怪", "HERO_11", 1, 2, "RLK_720"),
        new CoreUnlock("CORE_RLK_505", "髓骨使御者", "HERO_11", 7, 2, "RLK_505"),
        new CoreUnlock("CORE_RLK_063", "冰霜巨龙之怒", "HERO_11", 7, 2, "RLK_063"),
        new CoreUnlock("CORE_RLK_506", "白骨卫士指挥官", "HERO_11", 8, 2, "RLK_506"),
        new CoreUnlock("CORE_EDR_003", "法瑞克", "HERO_11", 8, 1, "CORE_EDR_003"),
        new CoreUnlock("RLK_223", "萨萨里安", "HERO_11", 9, 1, "RLK_223"),
        new CoreUnlock("CORE_RLK_086", "霜之哀伤", "HERO_11", 9, 1, "RLK_086"),
        new CoreUnlock("CORE_RLK_706", "亚历山德罗斯·莫格莱尼", "HERO_11", 10, 1, "RLK_706"),
        new CoreUnlock("CORE_CS2_188", "叫嚣的中士", "", 1, 2, "CS2_188"),
        new CoreUnlock("CORE_ULD_191", "欢快的同伴", "", 1, 2, "ULD_191"),
        new CoreUnlock("CORE_CS2_189", "精灵弓箭手", "", 1, 2, "CS2_189"),
        new CoreUnlock("CORE_UNG_809", "火羽精灵", "", 1, 2, "UNG_809"),
        new CoreUnlock("CORE_UNG_205", "冰川裂片", "", 1, 2, "UNG_205"),
        new CoreUnlock("CORE_ULD_723", "鱼人木乃伊", "", 1, 2, "ULD_723"),
        new CoreUnlock("CORE_GIL_558", "沼泽水蛭", "", 1, 2, "GIL_558"),
        new CoreUnlock("CORE_EX1_011", "巫医", "", 1, 2, "EX1_011"),
        new CoreUnlock("CORE_EX1_010", "狼人渗透者", "", 1, 2, "EX1_010"),
        new CoreUnlock("CORE_EX1_509", "鱼人招潮者", "", 5, 2, "EX1_509"),
        new CoreUnlock("CORE_WON_351", "蹩脚海盗", "", 5, 2, "WON_351"),
        new CoreUnlock("CORE_GVG_085", "吵吵机器人", "", 1, 2, "GVG_085"),
        new CoreUnlock("CORE_NEW1_018", "血帆袭击者", "", 1, 2, "NEW1_018"),
        new CoreUnlock("CORE_EX1_162", "恐狼前锋", "", 1, 2, "EX1_162"),
        new CoreUnlock("CORE_NEW1_023", "精灵龙", "", 1, 2, "NEW1_023"),
        new CoreUnlock("CORE_BT_156", "被禁锢的邪犬", "", 1, 2, "BT_156"),
        new CoreUnlock("CORE_ULD_271", "受伤的托维尔人", "", 1, 2, "ULD_271"),
        new CoreUnlock("CORE_EX1_096", "战利品贮藏者", "", 1, 2, "EX1_096"),
        new CoreUnlock("CORE_EX1_082", "疯狂投弹者", "", 1, 2, "EX1_082"),
        new CoreUnlock("CORE_REV_308", "迷宫向导", "", 1, 2, "REV_308"),
        new CoreUnlock("CORE_GVG_103", "微型战斗机甲", "", 1, 2, "GVG_103"),
        new CoreUnlock("CORE_EX1_506", "鱼人猎潮者", "", 1, 2, "EX1_506"),
        new CoreUnlock("CORE_KAR_062", "虚空幽龙史学家", "", 1, 2, "KAR_062"),
        new CoreUnlock("CORE_LOOT_413", "硬壳甲虫", "", 1, 2, "LOOT_413"),
        new CoreUnlock("CORE_DMF_067", "奖品商贩", "", 1, 2, "DMF_067"),
        new CoreUnlock("CS3_038", "红鳃锋颚战士", "", 1, 2, "CS3_038"),
        new CoreUnlock("CORE_EX1_059", "疯狂的炼金师", "", 6, 2, "EX1_059"),
        new CoreUnlock("CORE_SCH_713", "异教低阶牧师", "", 7, 2, "SCH_713"),
        new CoreUnlock("CS3_022", "雾帆劫掠者", "", 8, 2, "CS3_022"),
        new CoreUnlock("CORE_EX1_058", "日怒保卫者", "", 9, 2, "EX1_058"),
        new CoreUnlock("CORE_NEW1_020", "狂野炎术师", "", 10, 2, "NEW1_020"),
        new CoreUnlock("CORE_CFM_790", "卑劣的脏鼠", "", 11, 2, "CFM_790"),
        new CoreUnlock("CORE_NEW1_021", "末日预言者", "", 12, 2, "NEW1_021"),
        new CoreUnlock("CORE_EX1_007", "苦痛侍僧", "", 1, 2, "EX1_007"),
        new CoreUnlock("CORE_LOE_039", "A3型机械金刚", "", 1, 2, "LOE_039"),
        new CoreUnlock("CORE_GIL_534", "荆棘帮暴徒", "", 1, 2, "GIL_534"),
        new CoreUnlock("CORE_WON_141", "展馆茶杯", "", 1, 2, "WON_141"),
        new CoreUnlock("CORE_CS2_122", "团队领袖", "", 1, 2, "CS2_122"),
        new CoreUnlock("CORE_SW_072", "锈烂蝰蛇", "", 1, 2, "SW_072"),
        new CoreUnlock("CORE_UNG_928", "焦油爬行者", "", 1, 2, "UNG_928"),
        new CoreUnlock("CORE_EX1_103", "寒光先知", "", 13, 2, "EX1_103"),
        new CoreUnlock("Core_UNG_072", "石丘防御者", "", 13, 2, "UNG_072"),
        new CoreUnlock("CORE_DRG_403", "喷灯破坏者", "", 14, 2, "DRG_403"),
        new CoreUnlock("CORE_REV_023", "拆迁修理工", "", 15, 2, "REV_023"),
        new CoreUnlock("CORE_EX1_507", "鱼人领军", "", 16, 2, "EX1_507"),
        new CoreUnlock("CORE_EDR_004_2026", "迅猛龙先锋", "", 17, 2, "CORE_EDR_004"),
        new CoreUnlock("CORE_NEW1_027", "南海船长", "", 18, 2, "NEW1_027"),
        new CoreUnlock("CORE_NEW1_022", "恐怖海盗", "", 1, 2, "NEW1_022"),
        new CoreUnlock("CORE_UNG_084", "火羽凤凰", "", 1, 2, "UNG_084"),
        new CoreUnlock("CORE_ETC_111", "商品卖家", "", 1, 2, "ETC_111"),
        new CoreUnlock("CORE_SW_066", "王室图书管理员", "", 1, 2, "SW_066"),
        new CoreUnlock("CORE_CS2_179", "森金持盾卫士", "", 1, 2, "CS2_179"),
        new CoreUnlock("CORE_GIL_622", "吸血蚊", "", 19, 2, "GIL_622"),
        new CoreUnlock("CORE_EX1_043", "暮光幼龙", "", 20, 2, "EX1_043"),
        new CoreUnlock("CORE_EX1_005", "王牌猎人", "", 21, 2, "EX1_005"),
        new CoreUnlock("CORE_SCH_605", "止水湖蛇颈龙", "", 1, 2, "SCH_605"),
        new CoreUnlock("CORE_EX1_028", "荆棘谷猛虎", "", 1, 2, "EX1_028"),
        new CoreUnlock("CORE_REV_946", "蒸汽清洁器", "", 22, 2, "REV_946"),
        new CoreUnlock("CORE_GIL_623", "女巫森林灰熊", "", 22, 2, "GIL_623"),
        new CoreUnlock("Core_CS2_200", "石拳食人魔", "", 1, 2, "CS2_200"),
        new CoreUnlock("CORE_DRG_079", "辟法巨龙", "", 1, 2, "DRG_079"),
        new CoreUnlock("CORE_CS2_222", "暴风城勇士", "", 1, 2, "CS2_222"),
        new CoreUnlock("CORE_SW_068", "莫尔葛熔魔", "", 1, 2, "SW_068"),
        new CoreUnlock("CORE_UNG_848", "始生幼龙", "", 23, 2, "UNG_848"),
        new CoreUnlock("CORE_LOOT_137", "贪睡巨龙", "", 1, 2, "LOOT_137"),
        new CoreUnlock("CORE_YOP_034", "窜逃的黑翼龙", "", 24, 2, "YOP_034"),
        new CoreUnlock("CORE_EX1_012", "血法师萨尔诺斯", "", 25, 1, "EX1_012"),
        new CoreUnlock("CORE_EX1_189", "光明之翼", "", 26, 1, "EX1_189"),
        new CoreUnlock("CORE_EX1_100", "游学者周卓", "", 27, 1, "EX1_100"),
        new CoreUnlock("CORE_EX1_014", "穆克拉", "", 28, 1, "EX1_014"),
        new CoreUnlock("CORE_EX1_002", "黑骑士", "", 29, 1, "EX1_002"),
        new CoreUnlock("CORE_CFM_344", "飞火流星·芬杰", "", 30, 1, "CFM_344"),
        new CoreUnlock("CS3_025", "伦萨克大王", "", 31, 1, "CS3_025"),
        new CoreUnlock("CS3_024", "泰兰·弗丁", "", 31, 1, "CS3_024"),
        new CoreUnlock("CORE_KAR_061", "馆长", "", 32, 1, "KAR_061"),
        new CoreUnlock("CORE_EX1_110", "凯恩·血蹄", "", 33, 1, "EX1_110"),
        new CoreUnlock("CORE_AT_123", "冰喉", "", 34, 1, "AT_123"),
        new CoreUnlock("CORE_SCH_717", "钥匙专家阿拉巴斯特", "", 35, 1, "SCH_717"),
        new CoreUnlock("CS3_035", "永恒者诺兹多姆", "", 36, 1, "CS3_035"),
        new CoreUnlock("CORE_ULD_178", "希亚玛特", "", 37, 1, "ULD_178"),
        new CoreUnlock("CORE_GVG_114", "斯尼德的伐木机", "", 38, 1, "GVG_114"),
        new CoreUnlock("CORE_WON_145", "具象炉石", "", 39, 1, "WON_145"),
        new CoreUnlock("CORE_CFM_670", "诺格弗格市长", "", 40, 1, "CFM_670"),
    };
    // END GENERATED CORE UNLOCKS

    internal static readonly IReadOnlyDictionary<string, CoreUnlock> ById =
        new ReadOnlyDictionary<string, CoreUnlock>(Unlocks.ToDictionary(card => card.Id, StringComparer.Ordinal));
    internal static readonly IReadOnlyList<EngineCard> AvailableCards = Array.AsReadOnly(Cards.All
        .Where(card => ById.ContainsKey(card.Id) && card.Implemented && card.Collectible)
#if ENGINE_SOURCE
        .Where(OfflinePoolPolicy.Load().AllowsCard)
#endif
        .OrderBy(card => card.Id, StringComparer.Ordinal).ToArray());
    private static readonly HashSet<string> AvailableIds = new HashSet<string>(AvailableCards.Select(card => card.Id), StringComparer.Ordinal);

    internal static bool IsAvailable(string id) => id != null && AvailableIds.Contains(id);
    internal static int Level(int xp) => 1 + LevelThresholds.Skip(1).Count(threshold => xp >= threshold);
    internal static int Xp(string result, bool conceded) => conceded ? ConcededXp
        : result == "Won" ? WinXp : result == "Lost" ? LossXp : result == "Tied" ? TieXp : AbandonedXp;
    internal static string ClassName(string hero) => hero == "HERO_08" ? "Mage" : hero == "HERO_04" ? "Paladin"
        : hero == "HERO_09" ? "Priest" : hero == "HERO_01" ? "Warrior"
        : hero == "HERO_06" ? "Druid" : hero == "HERO_05" ? "Hunter" : hero == "HERO_03" ? "Rogue"
        : hero == "HERO_02" ? "Shaman" : hero == "HERO_07" ? "Warlock" : hero == "HERO_11" ? "Death Knight" : hero == "HERO_10" ? "Demon Hunter" : "Unknown";

    internal static string HeroForClass(string cls) => cls == "WARRIOR" ? "HERO_01" : cls == "SHAMAN" ? "HERO_02"
        : cls == "ROGUE" ? "HERO_03" : cls == "PALADIN" ? "HERO_04" : cls == "HUNTER" ? "HERO_05"
        : cls == "DRUID" ? "HERO_06" : cls == "WARLOCK" ? "HERO_07" : cls == "MAGE" ? "HERO_08"
        : cls == "PRIEST" ? "HERO_09" : cls == "DEMONHUNTER" ? "HERO_10" : cls == "DEATHKNIGHT" ? "HERO_11" : null;

    internal static Dictionary<string, int> Owned(IReadOnlyDictionary<string, int> xp, bool availableOnly = true)
    {
        int combined = NeutralBaseCombinedLevel + Heroes.Sum(hero => Level(xp.TryGetValue(hero, out int amount) ? amount : 0) - 1);
        return Unlocks.Where(card => (!availableOnly || AvailableIds.Contains(card.Id))
            && (card.Hero.Length == 0 ? combined : Level(xp.TryGetValue(card.Hero, out int amount) ? amount : 0)) >= card.Threshold)
            .ToDictionary(card => card.Id, card => card.Copies, StringComparer.Ordinal);
    }
}
