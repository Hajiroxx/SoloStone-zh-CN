using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

// Feats layout and point values for the native Journal "Feats" screens (owner 2026-10-28).
// Presentation only: unlock rules, rewards and the saved ledger live in LocalAchievements/LocalProfileAchievements.
// Owner-tweakable table: change a row's points (retail-like 5/10/25/50 scale), short tile text or placement here.
// Every catalog achievement must appear exactly once (GuardTests enforce it).
internal static class LocalAchievementFeatTable
{
    internal static readonly int[] PointScale = { 5, 10, 25, 50 };

    internal sealed class Category
    {
        internal string Id { get; }
        internal string Name { get; }
        // Retail ACHIEVEMENT_CATEGORY Icon code whose medallion art (and id) this category borrows.
        internal string RetailIcon { get; }
        internal IReadOnlyList<Subcategory> Subcategories { get; }
        internal Category(string id, string name, string retailIcon, params Subcategory[] subcategories)
        { Id = id; Name = name; RetailIcon = retailIcon; Subcategories = subcategories; }
    }

    internal sealed class Subcategory
    {
        internal string Id { get; }
        internal string Name { get; }
        // Retail ACHIEVEMENT_SUBCATEGORY icon code borrowed for the subcategory button (e.g. RANKED, BOH, ARENA).
        internal string RetailIcon { get; }
        internal IReadOnlyList<Row> Rows { get; }
        internal Subcategory(string id, string name, string retailIcon, params Row[] rows)
        { Id = id; Name = name; RetailIcon = retailIcon; Rows = rows; }
    }

    internal sealed class Row
    {
        internal string Id { get; }
        internal int Points { get; }
        // One line for the native tile; the inspection popup shows the full condition.
        internal string Summary { get; }
        internal Row(string id, int points, string summary) { Id = id; Points = points; Summary = summary; }
    }

    private static Row R(string id, int points, string summary) => new Row(id, points, summary);

    internal static readonly IReadOnlyList<Category> Categories = new[] {
        new Category("progression", "进度", "general",
            new Subcategory("career", "生涯", "WOLF",
                R("a-hundred-good-games", 25, "赢得 100 场合格的世界比赛。"),
                R("class-act", 50, "用 11 个职业各赢得 10 场合格比赛。"),
                R("the-board-is-a-workplace-hazard", 25, "击败 1,000 个敌方随从。"),
                R("world-tour", 25, "击败 25 个不同的具名世界 NPC。")),
            new Subcategory("ranked", "排位", "RANKED",
                R("welcome-to-legend", 25, "首次达到传说。"),
                R("among-the-hundred", 50, "以传说排名 100 或更佳完成一场排位比赛。"),
                R("there-can-be-only-one", 50, "以传说排名第 1 完成一场排位比赛。")),
            new Subcategory("arena-regular", "普通竞技场", "ARENA",
                R("arena-regular-three-of-a-kind", 25, "在普通竞技场中，携带三张相同的卡牌取得3胜。"),
                R("arena-regular-house-money", 25, "在普通竞技场中取得满胜。"),
                R("arena-regular-big-game-hunter", 50, "以5胜0负的战绩完成普通竞技场。")),
            new Subcategory("arena-classic", "经典竞技场", "ARENA",
                R("arena-classic-old-school", 25, "在经典竞技场中不选取传说卡牌并取得7胜。"),
                R("arena-classic-like-the-wind", 50, "在经典竞技场中取得满胜。"),
                R("arena-classic-flawless", 50, "以12胜0负的战绩完成经典竞技场。")),
            new Subcategory("arena-underground", "地下竞技场", "ARENA",
                R("arena-underground-second-wind", 25, "在地下竞技场中，套牌里带着至少一张重新选取的卡牌赢得一场对战。"),
                R("arena-underground-into-the-deep", 50, "在地下竞技场中取得满胜。"),
                R("arena-underground-out-of-reach", 50, "以12胜0负的战绩完成地下竞技场。")),
            new Subcategory("dungeon-run", "地下城冒险", "GRYPHON",
                DungeonRunAchievements.Feats().Select(feat => R(feat.Id, feat.Points, feat.Condition)).ToArray())),
        new Category("gameplay", "玩法", "gameplay",
            new Subcategory("signature", "标志性成就", "GRYPHON",
                R("calculated", 25, "以恰好 1 点生命值、0 点护甲获胜。"),
                R("out-of-cards-not-ideas", 25, "以空牌库和空手牌获胜。"),
                R("seven-card-pickup", 25, "一张法术摧毁七个敌方随从。"),
                R("thanks-ill-take-it-from-here", 50, "一个偷来的敌方随从造成致命一击。"),
                R("mutually-assured-destruction", 50, "同时摧毁双方英雄，形成自然平局。"),
                R("aggressively-average", 25, "只用免费/普通卡牌击败钻石/传说 NPC。"),
                R("call-an-ambulance", 25, "以 1–5 点生命值对抗 25+ 生命值开始回合，并在该回合获胜。"),
                R("fine-ill-do-it-myself", 10, "未打出随从牌的情况下，用英雄攻击获胜。"),
                R("absolutely-unnecessary", 25, "用一次 30+ 溢出伤害获胜。")),
            new Subcategory("match", "对局壮举", "HYDRA",
                R("respectfully-no", 10, "反制一张 8+ 费用的敌方法术，然后获胜。"),
                R("from-downtown", 25, "在空场对抗 30+ 生命值的情况下，一个回合内获胜。"),
                R("armored-division", 10, "获得 50 点护甲，并以剩余 25+ 护甲获胜。"),
                R("untouchable", 25, "不损失生命值击败钻石/传说 NPC。"),
                R("one-of-everything", 10, "控制六种不同随从类型的六个随从，然后获胜。"),
                R("family-reunion", 10, "控制同一类型的七个不同随从，然后获胜。"),
                R("topdecking-is-a-skill", 25, "空手牌时神抽一张法术，并用它造成致命伤害。"),
                R("hostile-takeover", 25, "同时控制三个偷来的敌方随从，然后获胜。"),
                R("no-time-to-explain", 10, "在第五个回合前击败钻石/传说 NPC。"),
                R("running-on-fumes", 10, "受到 10 点疲劳伤害并获胜。"),
                R("population-boom", 25, "一个回合内召唤 15 个随从，然后获胜。"),
                R("acceptable-losses", 10, "一个回合内摧毁七个己方随从，然后获胜。"),
                R("no-touching", 10, "用一张法术冻结五个敌方随从，并在该回合获胜。"),
                R("chain-reaction", 25, "一个回合内触发八个亡语，然后获胜。"),
                R("power-trip", 10, "用英雄技能对敌方英雄造成 20 点伤害，然后获胜。"),
                R("pocket-sized-problem", 10, "一个 1 点攻击力的随从造成精确致命伤害。"),
                R("not-today", 25, "一个复生随从挺过一个回合，随后攻击造成致命伤害。"),
                R("special-delivery", 25, "一个回合内爆掉三张敌方卡牌，然后获胜。"),
                R("borrowed-time", 25, "在额外回合中获胜。"),
                R("return-to-sender", 25, "一张从对手处获得的法术造成致命伤害。"))),
        // The native Journal has five category slots. Put deck construction alongside class challenges.
        new Category("classes", "职业与套牌", "adventures",
            new Subcategory("class-mastery", "职业挑战", "BOH",
                R("death-knight-grave-expenditure", 25, "在一场对战中消耗至少30份残骸并获胜。"),
                R("demon-hunter-face-value", 10, "用英雄在五个回合发起攻击并造成致命伤害。"),
                R("druid-ahead-of-the-curve", 25, "达到 10 点法力值，而对手不超过 5 点，然后获胜。"),
                R("hunter-whos-a-good-boy", 25, "起始卡组中的野兽以 20+ 攻击力造成致命伤害。"),
                R("mage-final-exam", 25, "一个回合内施放十个法术，并在该回合获胜。"),
                R("paladin-entry-level-position", 50, "一个白银之手新兵以 15+ 攻击力造成致命伤害。"),
                R("priest-we-can-rebuild-you", 25, "生命值降至 5 点，治疗 25 点，以满血获胜。"),
                R("rogue-combo-meal", 25, "一个回合内激活四次连击，然后获胜。"),
                R("shaman-the-whole-band", 50, "控制七个图腾（含全部四个基础图腾），然后获胜。"),
                R("warlock-damage-is-a-resource", 25, "受到 30 点自我伤害，然后以 10+ 生命值获胜。"),
                R("warrior-good-stats-for-the-cost", 50, "一个苏醒的石化食人魔打出制胜一击。")),
            new Subcategory("deck-challenges", "套牌挑战", "ARENA",
                R("no-copies-no-problem", 10, "用单张卡组击败钻石/传说 NPC。"),
                R("creature-feature", 10, "只用随从牌击败钻石/传说 NPC。"),
                R("words-not-violence", 10, "不用随从牌击败钻石/传说 NPC。"),
                R("no-famous-people", 25, "不用传说卡牌击败传说 NPC。"),
                R("home-team", 10, "不用中立卡牌击败钻石/传说 NPC。"),
                R("neutral-ground", 10, "只用中立卡牌击败钻石/传说 NPC。"),
                R("small-ball", 10, "只用 0–3 费用卡牌击败钻石/传说 NPC。"),
                R("heavy-reading", 10, "用 15+ 张 7+ 费用卡牌击败钻石/传说 NPC。"),
                R("one-expansion-stand", 10, "用单扩展包卡组击败钻石/传说 NPC。"),
                R("perfect-curve", 10, "用费用 1–7 各两张的卡组击败钻石/传说 NPC。"),
                R("made-to-measure", 25, "用十张你合成的卡牌击败钻石/传说 NPC。"))),
        new Category("collection", "收藏", "collection",
            new Subcategory("library", "馆藏", "CLASSIC",
                R("well-read", 25, "使用 250 张不同的可收藏卡牌。"),
                R("the-complete-works", 50, "拥有一个扩展包的完整可玩齐套。"),
                R("first-signature-mastery", 10, "通过卡牌精通解锁你的第一张异画卡牌。"),
                R("first-diamond-mastery", 25, "通过卡牌精通解锁你的第一张钻石卡。"),
                R("fifty-golden-masteries", 25, "通过卡牌精通解锁 50 张金色卡牌。"),
                R("all-premium-deck", 25, "用只含高级卡牌的个人卡组获胜。"))),
        new Category("modes", "游戏模式", "game_modes",
            new Subcategory("monster-hunt", "怪物狩猎", "GRYPHON",
                MonsterHuntAchievements.Feats().Select(feat => R(feat.Id, feat.Points, feat.Condition)).ToArray()),
            new Subcategory("solo-brawls", "单人乱斗", "GRYPHON",
                SoloBrawlAchievements.Feats().Select(feat => R(feat.Id, feat.Points, feat.Condition)).ToArray()))
    };
}

internal sealed class LocalFeat
{
    internal string Id, Name, Summary, Condition, RewardText, CategoryId, SubcategoryId;
    internal int NativeId, Points, Progress, Quota, SortOrder;
    internal bool Earned, Unclaimed;
    internal long UnlockedUnixSeconds;
    internal LocalAchievementReward Reward;
    internal bool Generated;
    internal IReadOnlyList<LocalFeatCard> Cards = Array.Empty<LocalFeatCard>();
    internal int RewardPremium;
}

internal sealed class LocalFeatCard
{
    internal string CardId;
    internal int DbfId, Premium, Copies;
}

internal sealed class LocalFeatStats
{
    internal int Points, AvailablePoints, Completed, Total, Unclaimed;
    internal int Percent => AvailablePoints <= 0 ? 0 : Points * 100 / AvailablePoints;
    internal static LocalFeatStats Of(IEnumerable<LocalFeat> feats)
    {
        var all = feats.Where(f => !f.Generated).ToArray();
        return new LocalFeatStats { Points = all.Where(f => f.Earned).Sum(f => f.Points), AvailablePoints = all.Sum(f => f.Points),
            Completed = all.Count(f => f.Earned), Total = all.Length, Unclaimed = all.Count(f => f.Unclaimed) };
    }
}

internal sealed class LocalFeatSubcategory
{
    internal string Id, Name, RetailIcon, SectionName;
    internal int NativeId, SectionNativeId;
    internal IReadOnlyList<LocalFeat> Feats;
    internal LocalFeatStats Stats;
}

internal sealed class LocalFeatCategory
{
    internal string Id, Name, RetailIcon;
    internal int NativeId;
    internal IReadOnlyList<LocalFeatSubcategory> Subcategories;
    internal LocalFeatStats Stats;
}

// Validated UI projection of one profile's achievements for the Feats screens. Never mutates profile state.
internal sealed class LocalAchievementFeats
{
    // Synthetic ids far above retail DBF ids; stable by table position, never saved.
    internal const int CategoryIdBase = 1_900_000_000, SubcategoryIdBase = 1_910_000_000,
        SectionIdBase = 1_920_000_000, AchievementIdBase = 1_930_000_000;
    internal static readonly IReadOnlyList<string> SupportedClasses = new[] {
        "DEATHKNIGHT", "DEMONHUNTER", "DRUID", "HUNTER", "MAGE", "PALADIN",
        "PRIEST", "ROGUE", "SHAMAN", "WARLOCK", "WARRIOR"
    };

    internal IReadOnlyList<LocalFeatCategory> Categories { get; }
    internal IReadOnlyList<LocalFeat> All { get; }
    internal LocalFeatStats Stats { get; }
    internal IReadOnlyList<LocalFeat> RecentlyCompleted => All.Where(f => f.Earned && !f.Generated)
        .OrderByDescending(f => f.Unclaimed).ThenByDescending(f => f.UnlockedUnixSeconds).ThenBy(f => f.SortOrder).ToArray();

    internal const int LevelIdBase = 1_940_000_000, MasteryIdBase = 1_950_000_000,
        TrackSectionIdBase = 1_960_000_000, TrackSubcategoryIdBase = 1_970_000_000;
    internal static bool IsNativeAchievementId(int id) => id >= AchievementIdBase && id < AchievementIdBase + 100_000
        || id >= LevelIdBase && id < LevelIdBase + 1_300 || id >= MasteryIdBase && id < MasteryIdBase + 4_000_000;
    internal static bool IsNativeSectionId(int id) => id >= SectionIdBase && id < SectionIdBase + 100_000
        || id >= TrackSectionIdBase && id < TrackSectionIdBase + 24;
    internal LocalFeat Find(int nativeId) => All.FirstOrDefault(f => f.NativeId == nativeId);
    internal LocalFeat Find(string id) => All.FirstOrDefault(f => f.Id == id);

    // Keep the bound rows and their parent counters in sync after a successful save.
    internal void MarkClaimed(LocalFeat feat)
    {
        if (!feat.Unclaimed) return;
        var category = Categories.Single(c => c.Id == feat.CategoryId);
        var sub = category.Subcategories.Single(s => s.Id == feat.SubcategoryId);
        feat.Unclaimed = false;
        Stats.Unclaimed--;
        category.Stats.Unclaimed--;
        sub.Stats.Unclaimed--;
    }

    private LocalAchievementFeats(LocalAchievementState state, LocalProfileData profile = null)
    {
        ValidateTable();
        Validate(state);
        var unlocks = state.Unlocks.ToDictionary(row => row.Id, row => row.UnlockedUtc, StringComparer.Ordinal);
        var unclaimed = new HashSet<string>(state.Unlocks.Where(row => row.Unclaimed).Select(row => row.Id), StringComparer.Ordinal);
        if (profile != null)
        {
            // A paused run mode's feats are left out entirely, earned rows included; they return when it is on again.
            foreach (var row in profile.DungeonRunFeatUnlocks.Where(feat => !LocalProfile.RunFeatHidden(feat.Id)))
            {
                unlocks.Add(row.Id, row.UnlockedUtc);
                if (row.Unclaimed) unclaimed.Add(row.Id);
            }
            foreach (var row in profile.MonsterHuntFeatUnlocks.Where(feat => !LocalProfile.RunFeatHidden(feat.Id)))
            {
                unlocks.Add(row.Id, row.UnlockedUtc);
                if (row.Unclaimed) unclaimed.Add(row.Id);
            }
            foreach (var row in profile.SoloBrawlFeatUnlocks.Where(feat => !LocalProfile.RunFeatHidden(feat.Id)))
            {
                unlocks.Add(row.Id, row.UnlockedUtc);
                if (row.Unclaimed) unclaimed.Add(row.Id);
            }
        }
        var catalog = LocalAchievementCatalog.All.ToDictionary(row => row.Id, StringComparer.Ordinal);
        var dungeon = profile?.Runs.FirstOrDefault(slot => slot.Definition == DungeonRunAchievements.Mode);
        var hunt = profile?.Runs.FirstOrDefault(slot => slot.Definition == MonsterHuntAchievements.Mode);
        var all = new List<LocalFeat>();
        var categories = new List<LocalFeatCategory>();
        int subIndex = 0, order = 0;
        for (int c = 0; c < LocalAchievementFeatTable.Categories.Count; c++)
        {
            var category = LocalAchievementFeatTable.Categories[c];
            var subs = new List<LocalFeatSubcategory>();
            foreach (var sub in category.Subcategories)
            {
                var feats = new List<LocalFeat>();
                // Hidden rows keep every other feat's native id: ids follow table and catalog positions, not what is shown.
                var rows = sub.Rows.Where(visible => !LocalProfile.RunFeatHidden(visible.Id)).ToArray();
                if (rows.Length == 0) { subIndex++; continue; }
                foreach (var row in rows)
                {
                    var definition = catalog[row.Id];
                    bool earned = unlocks.TryGetValue(row.Id, out string unlockedUtc);
                    int quota = Quota(row.Id);
                    var feat = new LocalFeat {
                        Id = row.Id, Name = definition.Name, Summary = row.Summary, Condition = definition.Condition,
                        Points = row.Points, Reward = definition.Reward, CategoryId = category.Id, SubcategoryId = sub.Id,
                        RewardText = definition.Reward.GrantKindCount == 0 ? row.Points + " Feats points"
                            : LocalAchievementPresentation.SavedRewardText(LocalAchievementGrantReceipt.FromCatalog(row.Id)),
                        NativeId = AchievementIdBase + CatalogIndex(row.Id), SortOrder = order++, Earned = earned, Unclaimed = unclaimed.Contains(row.Id), Quota = quota,
                        Progress = earned ? quota : Math.Max(0, Math.Min(quota, RawProgress(row.Id, state.Career, dungeon, hunt, profile?.Runs, unlocks))),
                        UnlockedUnixSeconds = earned ? UnixSeconds(unlockedUtc) : 0
                    };
                    feats.Add(feat); all.Add(feat);
                }
                subs.Add(new LocalFeatSubcategory { Id = sub.Id, Name = sub.Name, RetailIcon = sub.RetailIcon, NativeId = SubcategoryIdBase + subIndex,
                    SectionNativeId = SectionIdBase + subIndex, Feats = feats, Stats = LocalFeatStats.Of(feats) });
                subIndex++;
            }
            if (subs.Count == 0) continue;
            categories.Add(new LocalFeatCategory { Id = category.Id, Name = category.Name, RetailIcon = category.RetailIcon,
                NativeId = CategoryIdBase + c, Subcategories = subs, Stats = LocalFeatStats.Of(subs.SelectMany(s => s.Feats)) });
        }
        if (profile != null) AddTracks(profile, categories, all);
        Categories = categories; All = all; Stats = LocalFeatStats.Of(all);
    }

    internal static LocalAchievementFeats Create(LocalAchievementState snapshot) =>
        new LocalAchievementFeats(snapshot ?? throw new InvalidOperationException("Achievement state is missing."));

    internal static LocalAchievementFeats Create(LocalAchievementState state, LocalProfileData profile) =>
        new LocalAchievementFeats(state, profile ?? throw new ArgumentNullException(nameof(profile)));

    private static SabberStoneCore.Model.Card Definition(string id)
    {
        try { return id == null ? null : SabberStoneCore.Model.Cards.FromId(id); }
        catch (KeyNotFoundException) { return null; }
    }
    private static LocalFeatCard Card(string id, int premium, int copies) => new LocalFeatCard {
        CardId = id, DbfId = Definition(id)?.AssetId ?? 0, Premium = premium, Copies = copies
    };
    private static string CardText(LocalFeatCard card) => (card.Premium == 0 ? "" : new[] { "", "金色 ", "钻石 ", "异画 " }[card.Premium])
        + ZhCardNames.Get(card.CardId, Definition(card.CardId)?.Name ?? LocalClassRewards.Rewards.FirstOrDefault(row => row.CardId == card.CardId)?.Name ?? card.CardId) + (card.Copies > 1 ? " x" + card.Copies : "");
    private static LocalFeat Track(int id, string key, string name, string condition, int progress, int quota, bool earned,
        IEnumerable<LocalFeatCard> cards = null, LocalAchievementReward reward = null, long date = 0)
    {
        var items = (cards ?? Enumerable.Empty<LocalFeatCard>()).ToArray();
        string text = items.Length > 0 ? string.Join(", ", items.Select(CardText))
            : reward?.Dust > 0 ? reward.Dust + " 奥术之尘" : reward?.HeroSkinId ?? "头像";
        return new LocalFeat { NativeId = id, Id = key, Name = name, Summary = condition + "\n" + text, Condition = condition,
            Progress = Math.Max(0, Math.Min(Math.Max(0, quota), progress)), Quota = Math.Max(0, quota),
            Earned = earned, Generated = true, Cards = items, Reward = reward ?? new LocalAchievementReward(),
            RewardText = text, UnlockedUnixSeconds = date };
    }

    private static long GrantDate(LocalProfileData profile, Func<LocalMatchRecord, bool> granted) => profile.Matches.Where(granted)
        .Select(match => UnixSeconds(match.StartedUtc)).DefaultIfEmpty(0).Max();

    private static void AddTracks(LocalProfileData profile, List<LocalFeatCategory> categories, List<LocalFeat> all)
    {
        var xp = profile.ClassXp.ToDictionary(row => row.Hero, row => row.Xp, StringComparer.Ordinal);
        int combined = LocalCoreProgression.NeutralBaseCombinedLevel + LocalCoreProgression.Heroes.Sum(hero => LocalCoreProgression.Level(xp[hero]) - 1);
        for (int index = 0; index <= LocalCoreProgression.Heroes.Length; index++) {
            string hero = index < LocalCoreProgression.Heroes.Length ? LocalCoreProgression.Heroes[index] : "";
            // Sentences below are SoloStone English; only the standalone title follows the game language.
            string english = hero == "" ? "全部职业" : LocalCoreProgression.ClassName(hero);
            string name = hero == "" ? english : NativeStrings.ClassName(english);
            var levels = new List<LocalFeat>();
            foreach (var group in LocalCoreProgression.Unlocks.Where(row => row.Hero == hero).GroupBy(row => hero == "" ? Math.Max(LocalCoreProgression.NeutralBaseCombinedLevel, row.Threshold) : row.Threshold)) {
                int level = group.Key;
                // Earned by the level reached, not by owning the group's cards: a shop purchase or a #87 Classic reprint grant
                // can own a level's Core cards long before the level.
                bool earned = (hero == "" ? combined : LocalCoreProgression.Level(xp[hero])) >= level;
                levels.Add(Track(LevelIdBase + index * 100 + level, "level:" + index + ":" + level, "等级 " + level,
                    hero == "" ? "达到综合职业等级 " + level + "." : "达到" + name + "等级 " + level + ".",
                    hero == "" ? combined : xp[hero], hero == "" ? level : LocalCoreProgression.LevelThresholds[level - 1], earned,
                    group.Select(card => Card(card.Id, 0, card.Copies)), date: GrantDate(profile,
                        match => group.Any(card => match.UnlockedCardIds?.Contains(card.Id) == true))));
            }
            if (hero != "") {
                // Preview unclaimed levels in order, as settlement grants them, so two levels never show the same substitute.
                var claimed = profile.ClassRewardGrants;
                profile.ClassRewardGrants = new List<LocalClassRewardGrant>(claimed);
                foreach (var scheduled in LocalClassRewards.ActiveRewards.Where(row => row.Hero == hero).OrderBy(row => row.Level)) {
                    var grant = LocalClassRewards.Resolve(profile, hero, scheduled.Level);
                    bool earned = claimed.Any(row => row.Hero == hero && row.Level == scheduled.Level);
                    if (!earned) profile.ClassRewardGrants.Add(grant);
                    levels.Add(Track(LevelIdBase + index * 100 + scheduled.Level, "level:" + index + ":" + scheduled.Level,
                        "等级 " + scheduled.Level, "达到" + name + "等级 " + scheduled.Level + ".", xp[hero],
                        LocalCoreProgression.LevelThresholds[scheduled.Level - 1], earned,
                        grant.Dust == 0 ? new[] { Card(grant.CardId, grant.Premium, grant.Copies) } : null,
                        new LocalAchievementReward(dust: grant.Dust), Math.Max(UnixSeconds(grant.GrantedUtc), GrantDate(profile,
                            match => match.ClassRewardGrants?.Any(row => row.Hero == hero && row.Level == scheduled.Level) == true))));
                }
                profile.ClassRewardGrants = claimed;
                int wins = profile.Matches.Count(match => match.DeckHero == hero && LocalProfile.XpWin(match));
                foreach (string kind in new[] { "golden", "honored" }) {
                    var grant = profile.PortraitGrants.SingleOrDefault(row => row.Hero == hero && row.Kind == kind);
                    var portrait = LocalClassRewards.Portraits.Single(row => row.Hero == hero);
                    string card = grant?.CardId ?? (kind == "golden" ? hero : portrait.Honored);
                    var feat = Track(LevelIdBase + index * 100 + (kind == "golden" ? 61 : 62), "portrait:" + hero + ":" + kind,
                        (kind == "golden" ? "金色英雄" : "荣耀头像"), "使用" + name + "赢得对战。", wins,
                        kind == "golden" ? LocalClassRewards.GoldenPortraitWins : LocalClassRewards.HonoredPortraitWins,
                        grant != null, reward: new LocalAchievementReward(heroSkinId: card), date: Math.Max(UnixSeconds(grant?.GrantedUtc), GrantDate(profile,
                            match => match.PortraitGrants?.Any(row => row.Hero == hero && row.Kind == kind) == true)));
                    feat.RewardPremium = kind == "golden" ? 1 : 0;
                    feat.RewardText = (kind == "golden" ? "金色 " : "荣耀 ") + name + "头像";
                    feat.Summary = feat.Condition + "\n" + feat.RewardText;
                    levels.Add(feat);
                }
            }
            AddTrack(categories.Single(row => row.Id == "classes"), all, index, "levels:" + index, name, "等级奖励", levels);
        }
        var counts = LocalCardMastery.PointCounts(profile.Matches);
        var cardClasses = LocalCoreProgression.Heroes.Select(hero => SabberStoneCore.Model.Cards.FromId(hero).Class).ToArray();
        // Include missing Core/starter and shop cards, including grant-only cards when they have tiers.
        var pool = LocalCardCatalog.Supported.Concat(LocalShop.StandardCollectionCards)
            .Where(card => card.Collectible && LocalCardCatalog.InActiveMeta(card))
            // Keep rows the player already progressed or earned after a meta switch.
            .Concat(counts.Keys.Concat(profile.MasteryGrants.Select(row => row.CardId)).Select(Definition)
                .Where(card => card != null && card.Collectible))
            .GroupBy(card => card.Id, StringComparer.Ordinal).Select(group => group.First())
            // Multiclass cards have no single printed Class; assign once so their native ids stay unique.
            .Select(card => new { Card = card, Class = card.Class == SabberStoneCore.Enums.CardClass.INVALID
                ? cardClasses.FirstOrDefault(heroClass => LocalDecks.IsAllowedInDeck(card, heroClass)) : card.Class })
            .Where(row => row.Class != SabberStoneCore.Enums.CardClass.INVALID)
            .ToLookup(row => row.Class.ToString(), row => row.Card, StringComparer.Ordinal);
        // Index legacy receipt dates once instead of scanning match history for every collectible card.
        var dates = profile.MasteryGrants.Select(row => new { row.CardId, Date = UnixSeconds(row.GrantedUtc) })
            .Concat(profile.ClassRewardGrants.Where(row => row.CardId != null)
                .Select(row => new { row.CardId, Date = UnixSeconds(row.GrantedUtc) }))
            .Concat(profile.Matches.SelectMany(match => (match.MasteryGrants ?? Enumerable.Empty<LocalMasteryGrant>())
                .Select(row => row.CardId).Concat((match.ClassRewardGrants ?? Enumerable.Empty<LocalClassRewardGrant>())
                    .Select(row => row.CardId)).Where(id => id != null).Distinct(StringComparer.Ordinal)
                .Select(id => new { CardId = id, Date = UnixSeconds(match.StartedUtc) })))
            .GroupBy(row => row.CardId, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Max(row => row.Date), StringComparer.Ordinal);
        for (int index = 0; index <= LocalCoreProgression.Heroes.Length; index++) {
            string hero = index < LocalCoreProgression.Heroes.Length ? LocalCoreProgression.Heroes[index] : null;
            string cardClass = hero == null ? "NEUTRAL" : SabberStoneCore.Model.Cards.FromId(hero).Class.ToString();
            var mastery = new List<LocalFeat>();
            foreach (var card in pool[cardClass]) {
                string id = card.Id;
                counts.TryGetValue(id, out int points);
                var tiers = LocalCardMastery.Tiers(id, points, GrindTiers.Find(profile.GrindTier)).ToArray();
                if (tiers.Length == 0) continue;
                Func<LocalMasteryProgress, bool> done = tier => profile.MasteryGrants.Any(row => row.CardId == id && row.Premium == tier.Premium)
                    || LocalClassRewards.ProgressionAtLeast(profile, id, tier.Premium) >= LocalCrafting.Playset(id);
                var next = tiers.FirstOrDefault(tier => !done(tier));
                bool earned = next == null;
                next = next ?? tiers.Last();
                var feat = Track(checked(MasteryIdBase + card.AssetId * 4 + next.Premium), "mastery:" + id,
                    ZhCardNames.Get(id, card.Name) + " — " + new[] { "", "金色", "钻石", "异画" }[next.Premium],
                    "用这张卡在你的个人排位或休闲卡组中获胜（至少四个回合；不得认输）。",
                    next.Wins, next.RequiredWins, earned, new[] { Card(id, next.Premium, LocalCrafting.Playset(id)) },
                    date: dates.TryGetValue(id, out long date) ? date : 0);
                feat.Summary += "\n" + next.Wins + " / " + next.RequiredWins + " 胜";
                mastery.Add(feat);
            }
            AddTrack(categories.Single(row => row.Id == "collection"), all, 12 + index, "mastery:" + index,
                (hero == null ? NativeStrings.Get("GLOBAL_CLASS_NEUTRAL", "Neutral") : NativeStrings.ClassName(LocalCoreProgression.ClassName(hero))), "卡牌精通", mastery);
        }
        foreach (var feat in all.Where(row => !row.Generated && !row.Earned)) {
            int premium = feat.Id == "first-signature-mastery" ? 3 : feat.Id == "first-diamond-mastery" ? 2 : feat.Id == "fifty-golden-masteries" ? 1 : 0;
            if (premium != 0) feat.Progress = Math.Min(feat.Quota, profile.MasteryGrants.Count(row => row.Premium == premium && row.Copies > 0));
        }
        foreach (var category in categories) category.Stats = LocalFeatStats.Of(category.Subcategories.SelectMany(sub => sub.Feats));
    }

    private static void AddTrack(LocalFeatCategory category, List<LocalFeat> all, int index, string id, string name, string section, List<LocalFeat> feats)
    {
        feats = section == "卡牌精通"
            // Native sorts by status before SortOrder, so earned rows stay last like other tracks.
            ? feats.OrderBy(feat => feat.Earned).ThenByDescending(feat => feat.Progress > 0)
                .ThenBy(feat => Definition(feat.Cards[0].CardId).Cost)
                .ThenBy(feat => Definition(feat.Cards[0].CardId).Name, StringComparer.Ordinal).ThenBy(feat => feat.NativeId).ToList()
            : feats.OrderBy(feat => feat.Earned).ThenByDescending(feat => (double)feat.Progress / Math.Max(1, feat.Quota))
                .ThenBy(feat => feat.NativeId).ToList();
        for (int i = 0; i < feats.Count; i++) { feats[i].SortOrder = i; feats[i].CategoryId = category.Id; feats[i].SubcategoryId = id; }
        category.Subcategories = category.Subcategories.Concat(new[] { new LocalFeatSubcategory { Id = id, Name = name,
            RetailIcon = "CLASSIC", NativeId = TrackSubcategoryIdBase + index, SectionNativeId = TrackSectionIdBase + index,
            SectionName = section, Feats = feats, Stats = LocalFeatStats.Of(feats) } }).ToArray();
        all.AddRange(feats);
    }

    private static int CatalogIndex(string id)
    {
        var all = LocalAchievementCatalog.All;
        for (int i = 0; i < all.Count; i++) if (all[i].Id == id) return i;
        throw new InvalidOperationException("Feat table names an unknown achievement: " + id);
    }

    internal static void ValidateTable()
    {
        var rows = LocalAchievementFeatTable.Categories.SelectMany(c => c.Subcategories).SelectMany(s => s.Rows).ToArray();
        var catalog = LocalAchievementCatalog.All.Select(row => row.Id).ToArray();
        if (rows.Length != catalog.Length || !rows.Select(r => r.Id).OrderBy(id => id, StringComparer.Ordinal)
                .SequenceEqual(catalog.OrderBy(id => id, StringComparer.Ordinal)))
            throw new InvalidOperationException("Feat table must list every catalog achievement exactly once.");
        if (rows.Any(r => !LocalAchievementFeatTable.PointScale.Contains(r.Points) || string.IsNullOrWhiteSpace(r.Summary)))
            throw new InvalidOperationException("Feat rows need a point value from the scale and a summary.");
        if (LocalAchievementFeatTable.Categories.Any(c => c.Subcategories.Count == 0 || c.Subcategories.Any(s => s.Rows.Count == 0)))
            throw new InvalidOperationException("Feat categories and subcategories must not be empty.");
    }

    private static void Validate(LocalAchievementState state)
    {
        if (state.CatalogVersion != LocalAchievementCatalog.Version || state.Unlocks == null || state.Grants == null
            || state.Career == null || state.Unlocks.Count != state.Grants.Count)
            throw new InvalidOperationException("Feats refused invalid achievement state.");
        var known = new HashSet<string>(LocalAchievementCatalog.All.Select(row => row.Id), StringComparer.Ordinal);
        if (state.Unlocks.Any(row => row == null || !known.Contains(row.Id) || row.CatalogVersion != LocalAchievementCatalog.Version)
            || state.Unlocks.Select(row => row.Id).Distinct(StringComparer.Ordinal).Count() != state.Unlocks.Count
            || state.Grants.Any(row => !ValidGrant(row, known))
            || state.Grants.Select(row => row.AchievementId).Distinct(StringComparer.Ordinal).Count() != state.Grants.Count
            || !state.Unlocks.Select(row => row.Id).OrderBy(id => id, StringComparer.Ordinal)
                .SequenceEqual(state.Grants.Select(row => row.AchievementId).OrderBy(id => id, StringComparer.Ordinal)))
            throw new InvalidOperationException("Feats refused invalid achievement ledger.");
    }

    private static bool ValidGrant(LocalAchievementGrantReceipt row, HashSet<string> known)
    {
        if (row == null || !known.Contains(row.AchievementId)) return false;
        var expected = LocalAchievementGrantReceipt.FromCatalog(row.AchievementId);
        return row.CatalogVersion == expected.CatalogVersion && row.Gold == expected.Gold && row.Dust == expected.Dust
            && row.StandardPacks == expected.StandardPacks && row.CardBackId == expected.CardBackId
            && row.HeroSkinId == expected.HeroSkinId && row.LinkedMilestoneId == expected.LinkedMilestoneId
            && (row.CardBackId == 0 || AchievementExclusiveCosmetics.ContainsCardBack(row.CardBackId))
            && (row.HeroSkinId == null || AchievementExclusiveCosmetics.ContainsHeroSkin(row.HeroSkinId));
    }

    internal static int Quota(string id)
    {
        switch (id)
        {
            case "a-hundred-good-games": return 100;
            case "class-act": return SupportedClasses.Count;
            case "well-read": return 250;
            case "the-board-is-a-workplace-hazard": return 1000;
            case "world-tour": return 25;
            case "fifty-golden-masteries": return 50;
            case DungeonRunAchievements.AllClasses: return DungeonRunAchievements.Classes.Length;
            case DungeonRunAchievements.AllBosses: return DungeonRunAchievements.Bosses.Length;
            case DungeonRunAchievements.ThreeClears: return 3;
            case MonsterHuntAchievements.AllHeroes: return MonsterHuntAchievements.Hunters.Length;
            case MonsterHuntAchievements.ThreeClears: return 3;
            case SoloBrawlAchievements.ThreeClears: return 3;
            default: return 1;
        }
    }

    private static int RawProgress(string id, LocalAchievementCareer career, LocalRunSlot dungeon, LocalRunSlot hunt,
        IReadOnlyList<LocalRunSlot> runs, IReadOnlyDictionary<string, string> unlocks)
    {
        switch (id)
        {
            case "a-hundred-good-games": return career.EligibleWins;
            case "class-act":
                var wins = (career.ClassWins ?? new List<LocalAchievementClassWins>()).Where(row => row != null && row.Hero != null)
                    .GroupBy(row => row.Hero, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Max(row => row.Wins), StringComparer.Ordinal);
                return SupportedClasses.Count(hero => wins.TryGetValue(hero, out int count) && count >= 10);
            case "well-read": return career.PlayedCollectibleBaseCardIds?.Count ?? 0;
            case "the-board-is-a-workplace-hazard": return (int)Math.Min(int.MaxValue, Math.Max(0, career.CreditedEnemyMinionDeaths));
            case "world-tour": return career.DefeatedNpcIds?.Count ?? 0;
            case DungeonRunAchievements.AllClasses:
                return DungeonRunAchievements.Classes.Count(name => DungeonRunAchievements.Clears(dungeon, name) > 0);
            case DungeonRunAchievements.AllBosses:
                return DungeonRunAchievements.Bosses.Count(boss => unlocks.ContainsKey(DungeonRunAchievements.BossFeat(boss.Id)));
            case DungeonRunAchievements.ThreeClears:
                return DungeonRunAchievements.Classes.Max(name => DungeonRunAchievements.Clears(dungeon, name));
            case MonsterHuntAchievements.AllHeroes:
                return MonsterHuntAchievements.Hunters.Count(hunter => MonsterHuntAchievements.Clears(hunt, hunter.Class) > 0);
            case MonsterHuntAchievements.ThreeClears:
                return MonsterHuntAchievements.Hunters.Max(hunter => MonsterHuntAchievements.Clears(hunt, hunter.Class));
            case SoloBrawlAchievements.ThreeClears:
                return SoloBrawlAchievements.Brawls.Max(brawl => SoloBrawlAchievements.Clears(runs?.FirstOrDefault(slot => slot.Definition == brawl.Mode)));
            // made-to-measure is a per-match condition (ten crafted cards in the winning deck): a 0/1 bar, not an owned count.
            default: return 0;
        }
    }

    private static long UnixSeconds(string utc) =>
        DateTimeOffset.TryParse(utc, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset when)
            ? when.ToUnixTimeSeconds() : 0;

    // Full text for the native inspection popup: condition, reward, progress and eligibility.
    internal string Detail(LocalFeat feat)
    {
        string progress = feat.Quota > 1 ? "\n进度：" + feat.Progress + " / " + feat.Quota + (feat.Id.StartsWith("mastery:", StringComparison.Ordinal) ? " 胜" : "") : "";
        return feat.Condition + progress + "\n奖励：" + feat.RewardText + "\n"
            + (feat.Generated ? "通过进度自动授予，无需手动领取。" : Eligibility(feat.Id));
    }

    internal static string Eligibility(string id)
    {
        if (LocalAchievementCatalog.IsArenaFeat(id))
            return "仅统计指定竞技场模式的胜场，调试对局不计入。";
        if (DungeonRunAchievements.IsFeat(id))
            return "仅统计完成的地下城冒险，调试场景不计入。";
        if (MonsterHuntAchievements.IsFeat(id))
            return "统计完成的怪物狩猎及最终挑战，调试场景不计入。";
        if (SoloBrawlAchievements.IsFeat(id))
            return "统计已完成的单人乱斗，调试场景不计入。";
        if (id == "the-complete-works")
            return "收藏完成度使用持久的已拥有卡牌。衍生物和临时借用的卡牌不计。";
        if (id == "welcome-to-legend" || id == "among-the-hundred" || id == "there-can-be-only-one")
            return "关联的天梯里程碑使用已结算的排位结果。试玩不计。";
        return "合格的世界比赛计入。你的认输和试玩不计。";
    }
}
