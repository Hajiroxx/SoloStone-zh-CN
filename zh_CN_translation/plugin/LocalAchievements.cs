using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
#if ENGINE_SOURCE
using SabberStoneCore.Enums;
using SabberStoneCore.Model;
using EngineCard = SabberStoneCore.Model.Card;
using EngineZone = SabberStoneCore.Enums.Zone;
#endif

internal sealed class LocalAchievementDefinition
{
    internal string Id { get; }
    internal string Name { get; }
    internal string Condition { get; }
    internal LocalAchievementReward Reward { get; }

    internal LocalAchievementDefinition(string id, string name, string condition, LocalAchievementReward reward)
    {
        Id = id; Name = name; Condition = condition; Reward = reward;
    }

    internal LocalAchievementDefinition Copy() => new LocalAchievementDefinition(Id, Name, Condition, Reward.Copy());
}

internal sealed class LocalAchievementReward
{
    internal int Gold { get; }
    internal int Dust { get; }
    internal int StandardPacks { get; }
    internal int CardBackId { get; }
    internal string HeroSkinId { get; }
    internal string LinkedMilestoneId { get; }
    internal int GrantKindCount => (Gold != 0 ? 1 : 0) + (Dust != 0 ? 1 : 0) + (StandardPacks != 0 ? 1 : 0)
        + (CardBackId != 0 ? 1 : 0) + (HeroSkinId != null ? 1 : 0) + (LinkedMilestoneId != null ? 1 : 0);

    internal LocalAchievementReward(int gold = 0, int dust = 0, int standardPacks = 0, int cardBackId = 0,
        string heroSkinId = null, string linkedMilestoneId = null)
    {
        Gold = gold; Dust = dust; StandardPacks = standardPacks; CardBackId = cardBackId;
        HeroSkinId = heroSkinId; LinkedMilestoneId = linkedMilestoneId;
    }

    internal LocalAchievementReward Copy() => new LocalAchievementReward(Gold, Dust, StandardPacks, CardBackId,
        HeroSkinId, LinkedMilestoneId);
}

internal static class DungeonRunAchievements
{
    internal const string Mode = "loot";
    internal const string AllClasses = "dungeon-run-all-classes";
    internal const string AllBosses = "dungeon-run-all-bosses";
    internal const string AfterTie = "dungeon-run-after-tie";
    internal const string ThreeClears = "dungeon-run-three-clears";

    internal static readonly string[] Classes = new[] {
        "DRUID", "HUNTER", "MAGE", "PALADIN", "PRIEST", "ROGUE", "SHAMAN", "WARLOCK", "WARRIOR"
    }.Select(classId => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(classId.ToLowerInvariant())).ToArray();
    internal static readonly (string Id, string Name)[] Bosses = {
        ("azari-the-devourer", "吞噬者阿扎里"),
        ("king-togwaggle", "托瓦格尔国王"),
        ("the-darkness", "黑暗之主"),
        ("vustrasz-the-ancient", "远古巨龙弗斯特拉兹"),
        ("xol-the-unscathed", "毫发无伤的索尔")
    };

    static string ZhClass(string name) => name switch { "Druid"=>"德鲁伊","Hunter"=>"猎人","Mage"=>"法师","Paladin"=>"圣骑士","Priest"=>"牧师","Rogue"=>"潜行者","Shaman"=>"萨满祭司","Warlock"=>"术士","Warrior"=>"战士",_=>name };
    internal static string ClassFeat(string name) => "dungeon-run-clear-" + name.ToLowerInvariant();
    internal static string BossFeat(string id) => "dungeon-run-boss-" + id;
    internal static bool IsFeat(string id) => id != null && id.StartsWith("dungeon-run-", StringComparison.Ordinal);

    internal static IEnumerable<(string Id, string Name, string Condition, int Points)> Feats()
    {
        foreach (string name in Classes)
            yield return (ClassFeat(name), "地下城冒险：" + ZhClass(name), "使用" + ZhClass(name) + "通关地下城冒险。", 10);
        yield return (AllClasses, "地下城冒险：全部职业", "用全部九个职业通关地下城冒险。", 50);
        foreach (var boss in Bosses)
            yield return (BossFeat(boss.Id), "地下城冒险：" + boss.Name, "击败" + boss.Name + "（地下城冒险最终首领）。", 10);
        yield return (AllBosses, "地下城冒险：全部最终首领", "在你的通关过程中击败全部五个地下城冒险最终首领。", 50);
        yield return (AfterTie, "地下城冒险：第二次机会", "在该次冒险中与首领战打平后通关地下城冒险。", 25);
        yield return (ThreeClears, "地下城冒险：再度归来", "用同一个职业通关地下城冒险三次。", 25);
    }

    internal static int Clears(LocalRunSlot slot, string name)
    {
        var row = slot?.Wins.FirstOrDefault(wins => wins.Class == name.ToUpperInvariant());
        return row == null ? 0 : row.Runs - row.DebugRuns;
    }
}

internal static class MonsterHuntAchievements
{
    internal const string Mode = "gil";
    internal const string AllHeroes = "monster-hunt-all-heroes";
    internal const string Hagatha = "monster-hunt-hagatha";
    internal const string AfterTie = "monster-hunt-after-tie";
    internal const string ThreeClears = "monster-hunt-three-clears";

    internal static readonly (string Class, string Name, string HeroSkin)[] Hunters = {
        ("HUNTER", "训犬大师肖尔", "GILA_400h"), ("ROGUE", "苔丝·格雷迈恩", "GILA_500h3"),
        ("WARRIOR", "达利乌斯·克罗雷", "GILA_600h"), ("MAGE", "时光修补匠托奇", "GILA_900h")
    };

    internal const string HagathaHeroSkin = "TB_EVILBRM_HagathaH";

    internal static string HunterFeat(string cls) => "monster-hunt-clear-" + cls.ToLowerInvariant();
    internal static string HunterHeroSkin(string featId) =>
        string.Equals(featId, Hagatha, StringComparison.Ordinal) ? HagathaHeroSkin
        : Hunters.FirstOrDefault(hunter => string.Equals(HunterFeat(hunter.Class), featId, StringComparison.Ordinal)).HeroSkin;
    internal static bool IsHeroSkin(string cardId) =>
        cardId != null && (string.Equals(cardId, HagathaHeroSkin, StringComparison.Ordinal)
            || Hunters.Any(hunter => string.Equals(hunter.HeroSkin, cardId, StringComparison.Ordinal)));
    internal static bool IsFeat(string id) => id != null && id.StartsWith("monster-hunt-", StringComparison.Ordinal);

    internal static IEnumerable<(string Id, string Name, string Condition, int Points)> Feats()
    {
        foreach (var hunter in Hunters)
            yield return (HunterFeat(hunter.Class), "怪物狩猎：" + hunter.Name, "使用以下英雄通关怪物狩猎：" + hunter.Name + ".", 10);
        yield return (AllHeroes, "怪物狩猎：全员出击", "用全部四名猎人通关怪物狩猎。", 50);
        yield return (Hagatha, "怪物狩猎：女巫哈加莎", "在最终挑战中击败哈加莎。", 50);
        yield return (AfterTie, "怪物狩猎：第二次机会", "在一次怪物狩猎中与首领战平后通关。", 25);
        yield return (ThreeClears, "怪物狩猎：再来一局", "使用同一名猎人通关怪物狩猎三次。", 25);
    }

    internal static int Clears(LocalRunSlot slot, string cls) => DungeonRunAchievements.Clears(slot, cls);
}

internal static class SoloBrawlAchievements
{
    internal const string LeagueRevived = "solo-brawls-league-revived";
    internal const string AfterTie = "solo-brawls-after-tie";
    internal const string ThreeClears = "solo-brawls-three-clears";

    internal static readonly (string Mode, string FeatId, string Name, string Condition, int Points, int Rounds, string HeroSkin)[] Brawls = {
        ("loe-revival", LeagueRevived, "单人乱斗：探险者协会归来！", "通关“探险者协会归来！”。", 25, 5, "TB_LEAGUE_REVIVAL_Elise")
    };

    internal static bool IsMode(string mode) => Brawls.Any(brawl => brawl.Mode == mode);
    internal static string BrawlHeroSkin(string featId) =>
        Brawls.FirstOrDefault(brawl => string.Equals(brawl.FeatId, featId, StringComparison.Ordinal)).HeroSkin;
    internal static bool IsHeroSkin(string cardId) =>
        cardId != null && Brawls.Any(brawl => string.Equals(brawl.HeroSkin, cardId, StringComparison.Ordinal));
    internal static bool IsFeat(string id) => id != null && id.StartsWith("solo-brawls-", StringComparison.Ordinal);

    internal static IEnumerable<(string Id, string Name, string Condition, int Points)> Feats()
    {
        foreach (var brawl in Brawls)
            yield return (brawl.FeatId, brawl.Name, brawl.Condition, brawl.Points);
        yield return (AfterTie, "单人乱斗：第二次机会", "在一次单人乱斗中与首领战平后通关。", 25);
        yield return (ThreeClears, "单人乱斗：再来一局", "通关同一项单人乱斗三次。", 25);
    }

    internal static int Clears(LocalRunSlot slot) => slot?.Wins.Sum(wins => wins.Runs - wins.DebugRuns) ?? 0;
}

internal static class LocalAchievementCatalog
{
    internal const int Version = 1;
    private static readonly LocalAchievementDefinition[] Definitions = new[] {
        A("calculated", "精打细算", "在最终结算后以恰好 1 点生命值、0 点护甲获胜。", cardBackId: 519),
        A("out-of-cards-not-ideas", "手牌耗尽，脑力未尽", "在最终结算后，牌库和手牌均为 0 张的情况下获胜。", cardBackId: 516),
        A("seven-card-pickup", "七卡一扫", "你用一张法术消灭结算开始时场上的全部七个敌方随从；任何随从都不得通过回手、变形、控制权变更或仅沉默移除而离场。", gold: 200),
        A("thanks-ill-take-it-from-here", "多谢，我来接手", "一个先进入对手控制、随后转为己方控制的随从，发起攻击并对敌方英雄造成直接致命伤害。必须是同一个实体，而非生成的复制。", cardBackId: 166),
        A("mutually-assured-destruction", "同归于尽", "一次结算同时摧毁双方英雄，以自然平局结束对局。回合数上限导致的平局不计。", cardBackId: 452),
        A("aggressively-average", "平凡中的激进", "用一套只含免费/普通卡牌的合法个人卡组及备牌，击败排队中的钻石/传说世界 NPC。", standardPacks: 3),
        A("call-an-ambulance", "快叫救护车……", "在 1–5 点生命值、0 点护甲的情况下开始你的回合，对手生命值 25+，并在该回合内获胜。", gold: 200),
        A("fine-ill-do-it-myself", "行，我自己来", "在一场未打出任何随从牌的比赛中，用英雄的攻击造成致命伤害。由非随从牌召唤的随从是允许的。", dust: 150),
        A("absolutely-unnecessary", "完全没必要", "用一次伤害事件，对敌方英雄造成超出其剩余生命值与护甲之和至少 30 点的伤害并获胜。被减免的伤害和摧毁效果不计。", gold: 200),
        A("death-knight-grave-expenditure", "死亡骑士——墓穴开销", "在一场对战中消耗至少30份残骸并获胜。", heroSkinId: "HERO_11n"),
        A("demon-hunter-face-value", "恶魔猎手——打脸价值", "你的英雄在五个不同的回合发起攻击，并完成最后的致命一击。", heroSkinId: "HERO_10bm"),
        A("druid-ahead-of-the-curve", "德鲁伊——领先一步", "达到至少 10 点最大法力值，同时对手不超过 5 点最大法力值，然后获胜。临时的可花费法力值不计。", heroSkinId: "HERO_06k"),
        A("hunter-whos-a-good-boy", "猎人——谁是好孩子？", "起始卡组中的一只野兽在你的场面上挺过对手的一个回合，随后以至少 20 点攻击力造成致命伤害。", heroSkinId: "HERO_05ao"),
        A("mage-final-exam", "法师——期末考试", "在一个回合内施放十个法术，并在该回合获胜。自动重施以及为你施放卡牌的效果不计入你的出牌。", heroSkinId: "HERO_08f"),
        A("paladin-entry-level-position", "圣骑士——入门岗位", "一个白银之手新兵以至少 15 点攻击力造成致命伤害。它必须仍然是新兵，而非变形后的随从。", heroSkinId: "HERO_04am_Uther"),
        A("priest-we-can-rebuild-you", "牧师——我们能重塑你", "生命值降至 5 点或以下，随后为你的英雄实际恢复至少 25 点生命值，并在满血状态下获胜。护甲和过量治疗不计。", heroSkinId: "HERO_09bc"),
        A("rogue-combo-meal", "潜行者——连击套餐", "在一个回合内打出并激活四张连击牌，然后获胜。未激活的连击效果不计。", heroSkinId: "HERO_03i"),
        A("shaman-the-whole-band", "萨满——全员到齐", "同时控制七个图腾，包括四种基础英雄技能图腾各一个，然后获胜。", heroSkinId: "HERO_02k"),
        A("warlock-damage-is-a-resource", "术士——伤害是资源", "在一场比赛中，你的英雄因自己的卡牌或英雄技能受到至少 30 点实际伤害，然后在 10+ 生命值状态下获胜。生命值支付不算伤害。", heroSkinId: "HERO_07e"),
        A("warrior-good-stats-for-the-cost", "战士——物超所值", "起始卡组中的石化食人魔苏醒后，在你的场面上挺过一个完整对手回合，随后打出制胜的致命一击。", heroSkinId: "HERO_01ap_Boulderfist_h"),
        A("no-copies-no-problem", "没有复制，没有问题", "用起始主卡组和备牌中没有任何重复基础卡牌身份的卡组，击败排队中的钻石/传说世界 NPC。外观版本和等价重印视为同一身份。", dust: 200),
        A("creature-feature", "随从专场", "用只含随从牌的合法个人起始卡组和备牌，击败排队中的钻石/传说世界 NPC。", standardPacks: 2),
        A("words-not-violence", "以言代武", "用个人起始卡组和备牌中不含随从牌的卡组，击败排队中的钻石/传说世界 NPC。由其他类型卡牌召唤的随从是允许的。", dust: 200),
        A("no-famous-people", "没有名人", "用个人起始卡组和备牌中不含传说卡牌的卡组，击败排队中的传说世界 NPC。", standardPacks: 2),
        A("home-team", "主场作战", "用个人起始卡组和备牌中不含中立卡牌的卡组，击败排队中的钻石/传说世界 NPC。", gold: 150),
        A("neutral-ground", "中立地带", "用个人起始卡组和备牌中只含中立卡牌的卡组，击败排队中的钻石/传说世界 NPC。你的英雄和起始英雄技能除外。", standardPacks: 2),
        A("small-ball", "小球战术", "用个人起始卡组和备牌中每张卡基础费用不超过 3 的卡组，击败排队中的钻石/传说世界 NPC。", dust: 200),
        A("heavy-reading", "厚重大作", "用起始主卡组中至少有 15 张基础费用 7+ 卡牌的卡组，击败排队中的钻石/传说世界 NPC。", dust: 200),
        A("one-expansion-stand", "单扩展包秀", "用至少有 20 张主卡组卡牌来自同一扩展包、其余主卡组/备牌卡牌也必须来自该扩展包或核心系列的卡组，击败排队中的钻石/传说世界 NPC。", standardPacks: 2),
        A("perfect-curve", "完美曲线", "用起始主卡组在基础费用 1 到 7 的每个费用上至少有两张卡牌的卡组，击败排队中的钻石/传说世界 NPC。", gold: 200),
        A("respectfully-no", "恕难从命", "反制一张基础费用至少 8 的敌方法术，然后获胜。转移、减免伤害或移除其目标不算反制。", gold: 150),
        A("from-downtown", "从远处制胜", "在没有友方随从、敌方英雄生命值与护甲之和 30+ 的情况下开始你的回合，并在该回合获胜。", gold: 200),
        A("armored-division", "装甲师团", "在一场比赛中获得 50 点护甲，并以剩余至少 25 点护甲获胜。", dust: 200),
        A("untouchable", "不可触及", "在对局开始后，你的英雄从未损失生命值的情况下，击败钻石/传说 NPC 并获胜。损失护甲是允许的；玩家生命值支付会使成就无效。", dust: 200),
        A("one-of-everything", "各得其所", "同时控制至少六个能代表六种不同随从类型的随从，然后获胜。每个随从最多提供一种类型，包括双类型/全类型随从。", dust: 200),
        A("family-reunion", "家族团聚", "同时控制七个拥有不同基础卡牌身份、共享同一种随从类型的随从，然后获胜。七个相同的衍生物不计。", dust: 200),
        A("topdecking-is-a-skill", "神抽是门技术", "以空手牌开始你的回合；常规的回合开始抽牌是一张你作为第一个动作立即打出的法术，且该法术造成直接致命伤害。无额外抽牌或介入的玩家操作。", standardPacks: 2),
        A("hostile-takeover", "敌意收购", "同时控制三个先进入对手控制、随后转为己方控制的随从实体，然后获胜。生成的复制不计。", standardPacks: 2),
        A("no-time-to-explain", "没时间解释", "在第五个回合开始前，击败排队中的钻石/传说 NPC。真正的致命一击或 NPC 认输均符合条件；常规的短对局货币规则保持独立。", gold: 150),
        A("running-on-fumes", "油尽灯枯", "在一场比赛中，你的英雄受到至少 10 点实际疲劳伤害并获胜。被减免的伤害和完全由护甲吸收的伤害不计。", dust: 200),
        A("population-boom", "人口爆炸", "在一个回合内召唤 15 个友方随从，然后获胜。每次进场都计数，包括重新召唤；变形和控制权变更不计。", standardPacks: 2),
        A("acceptable-losses", "可接受的损失", "你自己的效果在一个回合内摧毁至少七个友方随从，然后获胜。攻击造成的战斗死亡和敌方造成的死亡不计。", dust: 200),
        A("no-touching", "禁止接触", "你用一张法术冻结至少五个原本未被冻结的敌方随从，然后在该回合获胜。", dust: 200),
        A("chain-reaction", "连锁反应", "在一个回合内，结算至少四个不同随从实体产生的八个友方亡语，然后获胜。每次亡语触发只计一次；被压制的亡语不计。", gold: 150),
        A("power-trip", "权力之瘾", "在一场比赛中，用你的英雄技能对敌方英雄造成至少 20 点伤害，然后获胜。英雄攻击、生成的随从和延迟的独立附魔不计。", dust: 200),
        A("pocket-sized-problem", "口袋大小的麻烦", "一个恰好 1 点攻击力的攻击随从，对敌方英雄造成精确致命伤害。触发伤害或其他效果终结对手的不算。", gold: 150),
        A("not-today", "不是今天", "一个通过复生返回的友方随从挺过接下来的对手回合，随后打出致命一击。不同的复制、复活或变形不计。", standardPacks: 2),
        A("special-delivery", "特快专递", "你的卡牌效果使对手在一个回合内至少三次在手牌已满时尝试抽牌（爆牌），然后获胜。敌方主动的抽牌不计。", dust: 200),
        A("borrowed-time", "借来的时间", "在卡牌效果授予你的真正额外回合中获胜。普通的跳过对手行动，或额外回合开始前对手认输不计。", gold: 200),
        A("return-to-sender", "退回发件人", "一张原本属于对手手牌或牌库、并实际转移到你手中的法术，造成直接致命伤害。创建的复制和偷来的随从攻击不算。", gold: 150),
        A("a-hundred-good-games", "一百场好局", "在你的职业生涯中赢得 100 场合格的世界比赛。失败不会重置进度。", standardPacks: 3),
        A("class-act", "职业典范", "用十一个起始英雄职业各赢得十场合格的世界比赛。之后的英雄变身不会改变职业计分。", standardPacks: 5),
        A("well-read", "博览群卡", "在合格比赛中使用 250 种不同的可收藏基础卡牌身份。等价重印和高级版本只计一次；衍生物和自动施放不计。", dust: 400),
        A("the-board-is-a-workplace-hazard", "战场是工伤高发地", "在合格比赛中击败 1,000 个敌方随从。只有由你的攻击/效果造成的死亡才计分；一次死亡只计一次，复活的随从可以再次死亡。敌方献祭、手牌爆牌、回手和控制权变更不计。", cardBackId: 138),
        A("the-complete-works", "全集收藏", "拥有一个受支持的非核心扩展包中每张可收藏卡牌的可玩齐套。将拥有的高级/普通复制合并至每张卡的可玩上限；排除衍生物和临时借用卡。", cardBackId: 189),
        A("world-tour", "环球巡演", "击败 25 个不同的具名世界 NPC 身份。改名和重赛不会增加不同的对手。", standardPacks: 3),
        A("made-to-measure", "量身定制", "用一套包含至少十种你此前合成且仍拥有的不同卡牌身份的个人卡组，击败排队中的钻石/传说 NPC。卡组必须使用这些身份；复制导入的配方不会绕过拥有权检查。", dust: 400),
        A("welcome-to-legend", "欢迎来到传说", "首次达到传说。", linkedMilestoneId: "legend"),
        A("among-the-hundred", "跻身百强", "首次以传说排名 100 或更佳完成一场已结算的排位比赛。", linkedMilestoneId: "legend:top-100"),
        A("there-can-be-only-one", "独一无二", "首次以传说排名第 1 完成一场已结算的排位比赛。", linkedMilestoneId: "legend:1"),
        A("first-signature-mastery", "异画初现", "通过卡牌精通解锁你的第一张异画卡牌。"),
        A("first-diamond-mastery", "钻石标准", "通过卡牌精通解锁你的第一张钻石卡。"),
        A("fifty-golden-masteries", "黄金馆藏", "通过卡牌精通解锁 50 张金色卡牌。"),
        A("all-premium-deck", "闪耀一切", "用一套每张卡都是高级版本的个人卡组，赢得一场至少四个回合的合格比赛。")
    }.Concat(DungeonRunAchievements.Feats().Select(feat => A(feat.Id, feat.Name, feat.Condition)))
        .Concat(MonsterHuntAchievements.Feats().Select(feat => A(feat.Id, feat.Name, feat.Condition,
            heroSkinId: MonsterHuntAchievements.HunterHeroSkin(feat.Id)))).Concat(new[] {
        A("arena-regular-three-of-a-kind", "三条", "在普通竞技场中，携带三张相同的卡牌取得3胜。", standardPacks: 1),
        A("arena-regular-house-money", "稳赚不赔", "在普通竞技场中取得满胜。", gold: 150),
        A("arena-regular-big-game-hunter", "王牌猎人", "以5胜0负的战绩完成普通竞技场。", heroSkinId: "HERO_05k"),
        A("arena-classic-old-school", "无橙也行", "在经典竞技场中不选取传说卡牌并取得7胜。", dust: 400),
        A("arena-classic-like-the-wind", "疾如风", "在经典竞技场中取得满胜。", heroSkinId: "HERO_02bu"),
        A("arena-classic-flawless", "最初的十二胜", "以12胜0负的战绩完成经典竞技场。", gold: 300),
        A("arena-underground-second-wind", "重整旗鼓", "在地下竞技场中，套牌里带着至少一张重新选取的卡牌赢得一场对战。", gold: 100),
        A("arena-underground-into-the-deep", "深入地下", "在地下竞技场中取得满胜。", heroSkinId: "HERO_10cb"),
        A("arena-underground-out-of-reach", "遥不可及", "以12胜0负的战绩完成地下竞技场。", gold: 600),
    }).Concat(SoloBrawlAchievements.Feats().Select(feat => A(feat.Id, feat.Name, feat.Condition,
        heroSkinId: SoloBrawlAchievements.BrawlHeroSkin(feat.Id)))).ToArray();

    internal static bool IsArenaFeat(string id) => id != null && id.StartsWith("arena-", StringComparison.Ordinal);

    internal static bool IsRunFeat(string id) => DungeonRunAchievements.IsFeat(id) || MonsterHuntAchievements.IsFeat(id) || SoloBrawlAchievements.IsFeat(id);

    internal static IReadOnlyList<LocalAchievementDefinition> All => Definitions.Select(x => x.Copy()).ToArray();

    internal static LocalAchievementDefinition Get(string id)
    {
        var definition = Definitions.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.Ordinal));
        return definition?.Copy();
    }

    private static LocalAchievementDefinition A(string id, string name, string condition, int gold = 0, int dust = 0,
        int standardPacks = 0, int cardBackId = 0, string heroSkinId = null, string linkedMilestoneId = null)
        => new LocalAchievementDefinition(id, name, condition,
            new LocalAchievementReward(gold, dust, standardPacks, cardBackId, heroSkinId, linkedMilestoneId));
}

public sealed class LocalDungeonRunFeatUnlock
{
    public string Id;
    public string UnlockedUtc;
    // Absent on older saves. Only new unlocks need a reward reveal.
    public bool Unclaimed;
    public bool ShouldSerializeUnclaimed() => Unclaimed;
    public bool Shown;
}

public sealed class LocalMonsterHuntFeatUnlock
{
    public string Id;
    public string UnlockedUtc;
    // Absent on older saves. Only new unlocks need a reward reveal.
    public bool Unclaimed;
    public bool ShouldSerializeUnclaimed() => Unclaimed;
    public bool Shown;
}

public sealed class LocalSoloBrawlFeatUnlock
{
    public string Id;
    public string UnlockedUtc;
    // Absent on older saves. Only new unlocks need a reward reveal.
    public bool Unclaimed;
    public bool ShouldSerializeUnclaimed() => Unclaimed;
    public bool Shown;
}

public sealed class LocalAchievementState
{
    public int CatalogVersion;
    public List<LocalAchievementUnlock> Unlocks = new List<LocalAchievementUnlock>();
    public List<LocalAchievementGrantReceipt> Grants = new List<LocalAchievementGrantReceipt>();
    public LocalAchievementCareer Career = new LocalAchievementCareer();
}

public sealed class LocalAchievementUnlock
{
    public string Id;
    public int CatalogVersion;
    public string UnlockedUtc;
    // Absent on older saves. Only new unlocks need a reward reveal.
    public bool Unclaimed;
    public bool ShouldSerializeUnclaimed() => Unclaimed;
    public string MatchId;
    public string Provenance;
    public bool ToastShown;
    public bool ShouldSerializeToastShown() => ToastShown;
    public LocalAchievementWitnessRecord Witness;
}

public sealed class LocalAchievementWitnessRecord
{
    public string Kind;
    public long Sequence;
    public long ResolutionId;
    public long CastId;
    public long AttackId;
    public int EntityId;
    public long Incarnation;
    public int Turn;
    public long Value;
    public string Identity;
    public List<int> EntityIds = new List<int>();
    public List<string> BaseCardIds = new List<string>();
}

public sealed class LocalAchievementGrantReceipt
{
    public string AchievementId;
    public int CatalogVersion;
    public int Gold;
    public int Dust;
    public int StandardPacks;
    public int CardBackId;
    public string HeroSkinId;
    public string LinkedMilestoneId;

    internal static LocalAchievementGrantReceipt FromCatalog(string achievementId)
    {
        var definition = LocalAchievementCatalog.Get(achievementId)
            ?? throw new ArgumentException("Unknown achievement id.", nameof(achievementId));
        return new LocalAchievementGrantReceipt {
            AchievementId = definition.Id,
            CatalogVersion = LocalAchievementCatalog.Version,
            Gold = definition.Reward.Gold,
            Dust = definition.Reward.Dust,
            StandardPacks = definition.Reward.StandardPacks,
            CardBackId = definition.Reward.CardBackId,
            HeroSkinId = definition.Reward.HeroSkinId,
            LinkedMilestoneId = definition.Reward.LinkedMilestoneId
        };
    }
}

public sealed class LocalAchievementCareer
{
    public int EligibleWins;
    public List<LocalAchievementClassWins> ClassWins = new List<LocalAchievementClassWins>();
    public List<string> PlayedCollectibleBaseCardIds = new List<string>();
    public long CreditedEnemyMinionDeaths;
    public List<string> DefeatedNpcIds = new List<string>();
    public List<string> CraftedBaseCardIds = new List<string>();
    public string CompletedExpansion;
    public int CompletedExpansionCatalogVersion;
}

public sealed class LocalAchievementClassWins
{
    public string Hero;
    public int Wins;
}

public sealed class LocalAchievementPendingContext
{
    public string MatchId;
    public bool EligibleWorldMatch;
    public bool PersonalDeck;
    public string StartingHero;
    public string StartingHeroClass;
    public List<LocalAchievementDeckCard> MainDeck = new List<LocalAchievementDeckCard>();
    public List<LocalAchievementDeckCard> Sideboards = new List<LocalAchievementDeckCard>();
    public List<string> CraftedAndOwnedBaseCardIds = new List<string>();
    public string QueuedNpcId;
    public double QueuedNpcRating;
    public string QueuedNpcBand;
}

public sealed class LocalAchievementDeckCard
{
    public string BaseCardId;
    public int Copies = 1;
    public string CardType;
    public string CardClass;
    public int BaseCost;
    public string Rarity;
    public string CardSet;
    public int Premium;
    public bool ShouldSerializePremium() => Premium != 0;
}

internal static class LocalAchievementContextBinding
{
    internal static string Create(LocalAchievementPendingContext pending)
    {
        if (pending == null) throw new ArgumentNullException(nameof(pending));
        var text = new StringBuilder();
        Add(text, pending.MatchId); Add(text, pending.EligibleWorldMatch ? "1" : "0");
        Add(text, pending.PersonalDeck ? "1" : "0"); Add(text, pending.StartingHero); Add(text, pending.StartingHeroClass);
        Add(text, pending.QueuedNpcId); Add(text, pending.QueuedNpcRating.ToString("R", CultureInfo.InvariantCulture));
        Add(text, pending.QueuedNpcBand);
        Cards(text, pending.MainDeck); Cards(text, pending.Sideboards);
        foreach (var id in (pending.CraftedAndOwnedBaseCardIds ?? new List<string>()).OrderBy(x => x, StringComparer.Ordinal)) Add(text, id);
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()))).Replace("-", "");
    }

    private static void Cards(StringBuilder text, IEnumerable<LocalAchievementDeckCard> cards)
    {
        var rows = (cards ?? Enumerable.Empty<LocalAchievementDeckCard>()).ToArray();
        Add(text, rows.Length.ToString(CultureInfo.InvariantCulture));
        foreach (var card in rows)
        {
            if (card == null) { Add(text, null); continue; }
            Add(text, card.BaseCardId); Add(text, card.Copies.ToString(CultureInfo.InvariantCulture)); Add(text, card.CardType);
            Add(text, card.CardClass); Add(text, card.BaseCost.ToString(CultureInfo.InvariantCulture)); Add(text, card.Rarity); Add(text, card.CardSet);
            if (card.Premium != 0) { Add(text, "premium"); Add(text, card.Premium.ToString(CultureInfo.InvariantCulture)); }
        }
    }

    private static void Add(StringBuilder text, string value)
    {
        value = value ?? string.Empty;
        text.Append(value.Length.ToString(CultureInfo.InvariantCulture)).Append(':').Append(value).Append(';');
    }
}

public sealed class LocalAchievementMatchEvidence
{
    internal string ContextBinding { get; }
    internal string MatchId { get; }
    internal string Result { get; }
    internal string StartingHero { get; }
    internal string OpponentNpcId { get; }
    internal string OpponentBand { get; }
    internal bool PlayerConceded { get; }
    internal bool OpponentConceded { get; }
    internal bool NaturalDraw { get; }
    internal bool Available { get; }
    internal string Fingerprint { get; }
    internal string SourceFingerprint { get; }
    internal int HumanControllerId { get; }
    internal int OpponentControllerId { get; }
    internal int HumanHeroId { get; }
    internal int OpponentHeroId { get; }
    // Live engine evidence failed validation: the match settles normally but earns no achievements or career progress.
    internal bool EvidenceInvalid => InvalidReason != null;
    internal string InvalidReason { get; private set; }
#if ENGINE_SOURCE
    internal IReadOnlyList<HistoryFact> Facts { get; }
#endif

    internal LocalAchievementMatchEvidence(string matchId, string result, string startingHero, string opponentNpcId,
        string opponentBand, bool playerConceded, bool opponentConceded, bool naturalDraw)
        : this(matchId, result, startingHero, opponentNpcId, opponentBand, playerConceded, opponentConceded,
            naturalDraw, null, null, false, 0, 0, 0, 0
#if ENGINE_SOURCE
            , Array.Empty<HistoryFact>()
#endif
            ) { }

    internal LocalAchievementMatchEvidence(string matchId, string result, string startingHero, string opponentNpcId,
        string opponentBand, bool playerConceded, bool opponentConceded, bool naturalDraw, bool available,
        int humanControllerId, int opponentControllerId, int humanHeroId, int opponentHeroId
#if ENGINE_SOURCE
        , IEnumerable<HistoryFact> facts
#endif
        ) : this(matchId, result, startingHero, opponentNpcId, opponentBand, playerConceded, opponentConceded,
            naturalDraw, null, null, available, humanControllerId, opponentControllerId, humanHeroId, opponentHeroId
#if ENGINE_SOURCE
            , facts
#endif
            ) { }

    internal LocalAchievementMatchEvidence(string matchId, string result, string startingHero, string opponentNpcId,
        string opponentBand, bool playerConceded, bool opponentConceded, bool naturalDraw, string contextBinding,
        string sourceFingerprint, bool available,
        int humanControllerId, int opponentControllerId, int humanHeroId, int opponentHeroId
#if ENGINE_SOURCE
        , IEnumerable<HistoryFact> facts
#endif
        )
    {
        ContextBinding = contextBinding; MatchId = matchId; Result = result; StartingHero = startingHero; OpponentNpcId = opponentNpcId;
        OpponentBand = opponentBand; PlayerConceded = playerConceded; OpponentConceded = opponentConceded;
        NaturalDraw = naturalDraw; Available = available; HumanControllerId = humanControllerId;
        OpponentControllerId = opponentControllerId; HumanHeroId = humanHeroId; OpponentHeroId = opponentHeroId;
        SourceFingerprint = sourceFingerprint;
        Fingerprint = available ? LocalAchievementFingerprint.Create(contextBinding, sourceFingerprint, result, startingHero,
            opponentNpcId, opponentBand, playerConceded, opponentConceded, naturalDraw) : null;
#if ENGINE_SOURCE
        Facts = Array.AsReadOnly((facts ?? Enumerable.Empty<HistoryFact>()).ToArray());
#endif
    }

    internal LocalAchievementMatchEvidence WithConcessions(bool playerConceded, bool opponentConceded) =>
        new LocalAchievementMatchEvidence(MatchId, Result, StartingHero, OpponentNpcId, OpponentBand,
            playerConceded, opponentConceded, NaturalDraw, ContextBinding, SourceFingerprint, Available, HumanControllerId, OpponentControllerId,
            HumanHeroId, OpponentHeroId
#if ENGINE_SOURCE
            , Facts
#endif
            ) { InvalidReason = InvalidReason };

    internal LocalAchievementMatchEvidence Invalidated(string reason)
    {
        var copy = WithConcessions(PlayerConceded, OpponentConceded);
        copy.InvalidReason = string.IsNullOrEmpty(reason) ? "invalid achievement evidence" : reason;
        return copy;
    }
}

internal static class LocalAchievementFingerprint
{
    internal static string Hash(string value)
    {
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty))).Replace("-", "");
    }

    internal static string Create(string context, string source, string result, string hero, string npc, string band,
        bool playerConceded, bool opponentConceded, bool naturalDraw)
    {
        var text = new StringBuilder();
        foreach (string value in new[] { context, source, result, hero, npc, band,
            playerConceded ? "1" : "0", opponentConceded ? "1" : "0", naturalDraw ? "1" : "0" })
        {
            string item = value ?? string.Empty;
            text.Append(item.Length.ToString(CultureInfo.InvariantCulture)).Append(':').Append(item).Append(';');
        }
        return Hash(text.ToString());
    }
}

internal abstract class LocalAchievementWitness
{
    internal long Sequence { get; }
    protected LocalAchievementWitness(long sequence) { Sequence = sequence; }
}

internal sealed class LocalAchievementTerminalWitness : LocalAchievementWitness
{
    internal LocalAchievementTerminalWitness(long sequence) : base(sequence) { }
}

internal sealed class LocalAchievementResolutionWitness : LocalAchievementWitness
{
    internal long ResolutionId { get; }
    internal long CastId { get; }
    internal IReadOnlyList<int> EntityIds { get; }
    internal LocalAchievementResolutionWitness(long sequence, long resolutionId, long castId, IEnumerable<int> entities)
        : base(sequence) { ResolutionId = resolutionId; CastId = castId; EntityIds = Array.AsReadOnly(entities.Distinct().ToArray()); }
}

internal sealed class LocalAchievementAttackWitness : LocalAchievementWitness
{
    internal long AttackId { get; }
    internal int EntityId { get; }
    internal long Incarnation { get; }
    internal LocalAchievementAttackWitness(long sequence, long attackId, int entityId, long incarnation)
        : base(sequence) { AttackId = attackId; EntityId = entityId; Incarnation = incarnation; }
}

internal sealed class LocalAchievementTurnWitness : LocalAchievementWitness
{
    internal int Turn { get; }
    internal LocalAchievementTurnWitness(long sequence, int turn) : base(sequence) { Turn = turn; }
}

internal sealed class LocalAchievementEntityWitness : LocalAchievementWitness
{
    internal int EntityId { get; }
    internal long Incarnation { get; }
    internal LocalAchievementEntityWitness(long sequence, int entityId, long incarnation)
        : base(sequence) { EntityId = entityId; Incarnation = incarnation; }
}

internal sealed class LocalAchievementDeckWitness : LocalAchievementWitness
{
    internal IReadOnlyList<string> BaseCardIds { get; }
    internal LocalAchievementDeckWitness(IEnumerable<string> ids) : base(0)
        { BaseCardIds = Array.AsReadOnly(ids.Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToArray()); }
}

internal sealed class LocalAchievementCareerWitness : LocalAchievementWitness
{
    internal long Value { get; }
    internal string Identity { get; }
    internal LocalAchievementCareerWitness(long value, string identity = null) : base(0) { Value = value; Identity = identity; }
}

internal sealed class LocalAchievementThresholdWitness : LocalAchievementWitness
{
    internal long Value { get; }
    internal LocalAchievementThresholdWitness(long sequence, long value) : base(sequence) { Value = value; }
}

internal sealed class LocalAchievementCandidate
{
    internal string Id { get; }
    internal LocalAchievementWitness Witness { get; }
    internal LocalAchievementCandidate(string id, LocalAchievementWitness witness)
    { Id = id; Witness = witness ?? throw new ArgumentNullException(nameof(witness)); }
}

internal sealed class LocalAchievementCareerDelta
{
    internal int EligibleWins { get; }
    internal string WinningHeroClass { get; }
    internal IReadOnlyList<string> PlayedCollectibleBaseCardIds { get; }
    internal long CreditedEnemyMinionDeaths { get; }
    internal string DefeatedNpcId { get; }
    internal LocalAchievementCareerDelta(int wins, string heroClass, IEnumerable<string> played, long deaths, string npc)
    {
        EligibleWins = wins; WinningHeroClass = heroClass;
        PlayedCollectibleBaseCardIds = Array.AsReadOnly((played ?? Enumerable.Empty<string>()).Distinct(StringComparer.Ordinal).ToArray());
        CreditedEnemyMinionDeaths = deaths; DefeatedNpcId = npc;
    }
    internal static readonly LocalAchievementCareerDelta Empty = new LocalAchievementCareerDelta(0, null, null, 0, null);
}

internal sealed class LocalAchievementEvaluation
{
    internal IReadOnlyList<LocalAchievementCandidate> Earned { get; }
    internal LocalAchievementCareerDelta CareerDelta { get; }
    internal LocalAchievementEvaluation(IEnumerable<LocalAchievementCandidate> earned, LocalAchievementCareerDelta delta)
    { Earned = Array.AsReadOnly(earned.ToArray()); CareerDelta = delta; }
}

internal sealed class LocalAchievementLedgerContext
{
    internal string CompletedExpansion { get; }
    internal int CompletedExpansionCatalogVersion { get; }
    internal IReadOnlyCollection<string> MilestoneIds { get; }
    internal int GoldenMasteries, SignatureMasteries, DiamondMasteries, Turns;
    internal LocalAchievementLedgerContext(string expansion = null, int catalogVersion = 0, IEnumerable<string> milestones = null, IEnumerable<LocalMasteryGrant> mastery = null, int turns = 0)
    {
        Turns = turns;
        var grants = (mastery ?? Enumerable.Empty<LocalMasteryGrant>()).Where(row => row.Copies > 0).ToArray();
        GoldenMasteries = grants.Count(row => row.Premium == 1); SignatureMasteries = grants.Count(row => row.Premium == 3);
        DiamondMasteries = grants.Count(row => row.Premium == 2);
        CompletedExpansion = expansion; CompletedExpansionCatalogVersion = catalogVersion;
        MilestoneIds = Array.AsReadOnly((milestones ?? Enumerable.Empty<string>()).Distinct(StringComparer.Ordinal).ToArray());
    }
    internal static readonly LocalAchievementLedgerContext Empty = new LocalAchievementLedgerContext();
}

internal static class LocalAchievementEvaluator
{
    internal static LocalAchievementEvaluation Evaluate(LocalAchievementPendingContext pending,
        LocalAchievementMatchEvidence evidence, LocalAchievementCareer prior, IReadOnlyCollection<string> alreadyUnlocked) =>
        Evaluate(pending, evidence, prior, alreadyUnlocked, LocalAchievementLedgerContext.Empty);

    internal static LocalAchievementEvaluation Evaluate(LocalAchievementPendingContext pending,
        LocalAchievementMatchEvidence evidence, LocalAchievementCareer prior, IReadOnlyCollection<string> alreadyUnlocked,
        LocalAchievementLedgerContext ledger)
    {
        if (pending == null) throw new ArgumentNullException(nameof(pending));
        if (evidence == null) throw new ArgumentNullException(nameof(evidence));
        if (prior == null) throw new ArgumentNullException(nameof(prior));
        if (alreadyUnlocked == null) throw new ArgumentNullException(nameof(alreadyUnlocked));
        ledger = ledger ?? LocalAchievementLedgerContext.Empty;
        if (!string.Equals(pending.MatchId, evidence.MatchId, StringComparison.Ordinal)
            || !string.Equals(pending.StartingHero, evidence.StartingHero, StringComparison.Ordinal)
            || !string.Equals(pending.QueuedNpcId, evidence.OpponentNpcId, StringComparison.Ordinal)
            || !string.Equals(pending.QueuedNpcBand, evidence.OpponentBand, StringComparison.Ordinal))
            throw new InvalidOperationException("Achievement evidence does not match pending context.");
        if (evidence.Available && !string.Equals(evidence.ContextBinding, LocalAchievementContextBinding.Create(pending), StringComparison.Ordinal))
            throw new InvalidOperationException("Achievement evidence is not bound to the frozen pending context.");
        if (!pending.EligibleWorldMatch || !evidence.Available || evidence.EvidenceInvalid || evidence.PlayerConceded
            || (evidence.Result != "Won" && evidence.Result != "Lost" && evidence.Result != "Tied"))
            return new LocalAchievementEvaluation(Array.Empty<LocalAchievementCandidate>(), LocalAchievementCareerDelta.Empty);
#if ENGINE_SOURCE
        var context = new EvaluationContext(pending, evidence, prior, ledger);
        var unlocked = new HashSet<string>(alreadyUnlocked, StringComparer.Ordinal);
        var earned = new List<LocalAchievementCandidate>();
        foreach (var definition in LocalAchievementCatalog.All)
        {
            if (unlocked.Contains(definition.Id) || LocalAchievementCatalog.IsRunFeat(definition.Id) || LocalAchievementCatalog.IsArenaFeat(definition.Id)) continue;
            var witness = context.Witness(definition.Id);
            if (witness != null) earned.Add(new LocalAchievementCandidate(definition.Id, witness));
        }
        return new LocalAchievementEvaluation(earned, context.Delta);
#else
        return new LocalAchievementEvaluation(Array.Empty<LocalAchievementCandidate>(), LocalAchievementCareerDelta.Empty);
#endif
    }

#if ENGINE_SOURCE
    private sealed class EvaluationContext
    {
        private readonly LocalAchievementPendingContext pending;
        private readonly LocalAchievementMatchEvidence evidence;
        private readonly LocalAchievementCareer prior;
        private readonly LocalAchievementLedgerContext ledger;
        private readonly HistoryFact[] facts;
        private readonly MatchTerminalFact terminal;
        private readonly BoardTimeline board;
        private readonly Dictionary<long, DamageResolvedHistoryFact> damageBySequence;
        private readonly HashSet<string> afterPlayed;
        private readonly Dictionary<string, int> afterClassWins;
        private readonly HashSet<string> afterNpcs;
        internal LocalAchievementCareerDelta Delta { get; }
        private bool Won => evidence.Result == "Won";
        private int Human => evidence.HumanControllerId;
        private int Opponent => evidence.OpponentControllerId;

        internal EvaluationContext(LocalAchievementPendingContext pending, LocalAchievementMatchEvidence evidence,
            LocalAchievementCareer prior, LocalAchievementLedgerContext ledger)
        {
            this.pending = pending; this.evidence = evidence; this.prior = prior; this.ledger = ledger;
            facts = evidence.Facts.ToArray();
            terminal = facts.OfType<MatchTerminalFact>().Single();
            board = new BoardTimeline(facts, Human);
            damageBySequence = facts.OfType<DamageResolvedHistoryFact>().ToDictionary(x => x.Sequence);
            var played = facts.OfType<CardPlayedFact>().Where(x => x.ControllerId == Human && x.DefinitionKnown)
                .Select(x => x.Definition.Materialize()).Where(x => x.Collectible).Select(x => LocalCardCatalog.CopyGroup(x.Id));
            long creditedDeaths = facts.OfType<MinionDiedFact>().LongCount(CreditedEnemyDeath);
            int wins = Won ? 1 : 0;
            string heroClass = wins == 0 ? null : pending.StartingHeroClass;
            string npc = wins == 0 ? null : pending.QueuedNpcId;
            Delta = new LocalAchievementCareerDelta(wins, heroClass, played, creditedDeaths, npc);
            afterPlayed = new HashSet<string>(prior.PlayedCollectibleBaseCardIds ?? new List<string>(), StringComparer.Ordinal);
            afterPlayed.UnionWith(Delta.PlayedCollectibleBaseCardIds);
            afterClassWins = (prior.ClassWins ?? new List<LocalAchievementClassWins>()).Where(x => x != null && x.Hero != null)
                .GroupBy(x => x.Hero, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Sum(y => y.Wins), StringComparer.Ordinal);
            if (heroClass != null) afterClassWins[heroClass] = afterClassWins.TryGetValue(heroClass, out int count) ? count + 1 : 1;
            afterNpcs = new HashSet<string>(prior.DefeatedNpcIds ?? new List<string>(), StringComparer.Ordinal);
            if (npc != null) afterNpcs.Add(npc);
        }

        internal LocalAchievementWitness Witness(string id)
        {
            bool win = Won;
            switch (id)
            {
                case "first-signature-mastery": return ledger.SignatureMasteries >= 1 ? new LocalAchievementCareerWitness(ledger.SignatureMasteries) : null;
                case "first-diamond-mastery": return ledger.DiamondMasteries >= 1 ? new LocalAchievementCareerWitness(ledger.DiamondMasteries) : null;
                case "fifty-golden-masteries": return ledger.GoldenMasteries >= 50 ? new LocalAchievementCareerWitness(ledger.GoldenMasteries) : null;
                case "all-premium-deck": return win && ledger.Turns >= 4 && pending.PersonalDeck && MainCards().Any()
                    && Cards().All(card => card.Premium >= 1 && card.Premium <= 3) ? DeckWitness() : null;
                case "calculated": return win && HumanTerminal().Health == 1 && HumanTerminal().Armor == 0 ? TerminalWitness() : null;
                case "out-of-cards-not-ideas": return win && HumanTerminal().Hand == 0 && HumanTerminal().Deck == 0 ? TerminalWitness() : null;
                case "seven-card-pickup": return win ? SpellClear() : null;
                case "thanks-ill-take-it-from-here": return win ? StolenLethal() : null;
                case "mutually-assured-destruction": return MutualDestruction();
                case "aggressively-average": return win && DeckGate() && Cards().All(x => x.Rarity == "FREE" || x.Rarity == "COMMON") ? DeckWitness() : null;
                case "call-an-ambulance": return win ? TurnStartWin(x => x.HeroHealth >= 1 && x.HeroHealth <= 5 && x.HeroArmor == 0 && x.OpposingHeroHealth >= 25) : null;
                case "fine-ill-do-it-myself": return win && !facts.OfType<CardPlayedFact>().Any(x => x.ControllerId == Human && x.CardType == CardType.MINION) ? HeroAttackLethal() : null;
                case "absolutely-unnecessary": return win ? Overkill() : null;
                case "death-knight-grave-expenditure": return ClassWin("DEATHKNIGHT") && facts.OfType<CorpseSpentFact>().Where(x => x.ControllerId == Human).Sum(x => x.Amount) >= 30 ? Threshold(facts.OfType<CorpseSpentFact>().Last(x => x.ControllerId == Human).Sequence, 30) : null;
                case "demon-hunter-face-value": return ClassWin("DEMONHUNTER") ? HeroFiveTurnLethal() : null;
                case "druid-ahead-of-the-curve": return ClassWin("DRUID") ? ManaLead() : null;
                case "hunter-whos-a-good-boy": return ClassWin("HUNTER") ? StartingMinionSurvivalLethal(x => x.IsRace(Race.BEAST), 20, null, false) : null;
                case "mage-final-exam": return ClassWin("MAGE") ? TenSpellTurn() : null;
                case "paladin-entry-level-position": return ClassWin("PALADIN") ? RecruitLethal() : null;
                case "priest-we-can-rebuild-you": return ClassWin("PRIEST") ? PriestRecovery() : null;
                case "rogue-combo-meal": return ClassWin("ROGUE") ? FourCombos() : null;
                case "shaman-the-whole-band": return ClassWin("SHAMAN") ? SevenTotems() : null;
                case "warlock-damage-is-a-resource": return ClassWin("WARLOCK") && HumanTerminal().Health >= 10 ? SelfDamage() : null;
                case "warrior-good-stats-for-the-cost": return ClassWin("WARRIOR") ? OgreLethal() : null;
                case "no-copies-no-problem": return win && DeckGate() && Cards().GroupBy(x => LocalCardCatalog.CopyGroup(x.BaseCardId), StringComparer.Ordinal).All(x => x.Sum(y => y.Copies) == 1) ? DeckWitness() : null;
                case "creature-feature": return win && DeckGate() && Cards().All(x => x.CardType == "MINION") ? DeckWitness() : null;
                case "words-not-violence": return win && DeckGate() && Cards().All(x => x.CardType != "MINION") ? DeckWitness() : null;
                case "no-famous-people": return win && DeckGate(true) && Cards().All(x => x.Rarity != "LEGENDARY") ? DeckWitness() : null;
                case "home-team": return win && DeckGate() && Cards().All(x => x.CardClass != "NEUTRAL") ? DeckWitness() : null;
                case "neutral-ground": return win && DeckGate() && Cards().All(x => x.CardClass == "NEUTRAL") ? DeckWitness() : null;
                case "small-ball": return win && DeckGate() && Cards().All(x => x.BaseCost <= 3) ? DeckWitness() : null;
                case "heavy-reading": return win && DeckGate() && MainCards().Where(x => x.BaseCost >= 7).Sum(x => x.Copies) >= 15 ? DeckWitness() : null;
                case "one-expansion-stand": return win && DeckGate() ? OneExpansion() : null;
                case "perfect-curve": return win && DeckGate() && Enumerable.Range(1, 7).All(cost => MainCards().Where(x => x.BaseCost == cost).Sum(x => x.Copies) >= 2) ? DeckWitness() : null;
                case "respectfully-no": return win ? CounterLargeSpell() : null;
                case "from-downtown": return win ? TurnStartWin(x => x.FriendlyMinionCount == 0 && x.OpposingHeroHealth + x.OpposingHeroArmor >= 30) : null;
                case "armored-division": return win && facts.OfType<ArmorGainedFact>().Where(x => x.ControllerId == Human).Sum(x => x.Amount) >= 50 && HumanTerminal().Armor >= 25 ? Threshold(terminal.Sequence, HumanTerminal().Armor) : null;
                case "untouchable": return win && NpcGate() && !facts.OfType<HeroHealthChangedFact>().Any(x => x.ControllerId == Human && x.NewHealth < x.OldHealth) ? TerminalWitness() : null;
                case "one-of-everything": return win ? SixTypes() : null;
                case "family-reunion": return win ? SevenFamily() : null;
                case "topdecking-is-a-skill": return win ? TopdeckLethal() : null;
                case "hostile-takeover": return win ? ThreeStolen() : null;
                case "no-time-to-explain": return win && NpcGate() && facts.OfType<TurnStartedFact>().Count(x => x.ControllerId == Human) < 5 ? TerminalWitness() : null;
                case "running-on-fumes": return win && facts.OfType<DamageResolvedHistoryFact>().Where(x => x.VictimControllerId == Human && x.Cause == HistoryDamageCause.Fatigue).Sum(x => x.HealthDamage) >= 10 ? Threshold(terminal.Sequence, 10) : null;
                case "population-boom": return win ? PerTurnCount<MinionSummonedFact>(x => x.ControllerId == Human, 15) : null;
                case "acceptable-losses": return win ? FriendlyEffectDeaths() : null;
                case "no-touching": return win ? FreezeFive() : null;
                case "chain-reaction": return win ? DeathrattleEight() : null;
                case "power-trip": return win ? HeroPowerDamage() : null;
                case "pocket-sized-problem": return win ? OneAttackExactLethal() : null;
                case "not-today": return win ? RebornLethal() : null;
                case "special-delivery": return win ? BurnThree() : null;
                case "borrowed-time": return win ? ExtraTurnWin() : null;
                case "return-to-sender": return win ? StolenSpellLethal() : null;
                case "a-hundred-good-games": return prior.EligibleWins + Delta.EligibleWins >= 100 ? new LocalAchievementCareerWitness(prior.EligibleWins + Delta.EligibleWins) : null;
                case "class-act": return SupportedClasses.All(x => afterClassWins.TryGetValue(x, out int count) && count >= 10) ? new LocalAchievementCareerWitness(afterClassWins.Values.Sum()) : null;
                case "well-read": return afterPlayed.Count >= 250 ? new LocalAchievementCareerWitness(afterPlayed.Count) : null;
                case "the-board-is-a-workplace-hazard": return prior.CreditedEnemyMinionDeaths + Delta.CreditedEnemyMinionDeaths >= 1000 ? new LocalAchievementCareerWitness(prior.CreditedEnemyMinionDeaths + Delta.CreditedEnemyMinionDeaths) : null;
                case "the-complete-works": return !string.IsNullOrEmpty(ledger.CompletedExpansion) && ledger.CompletedExpansionCatalogVersion > 0 ? new LocalAchievementCareerWitness(ledger.CompletedExpansionCatalogVersion, ledger.CompletedExpansion) : null;
                case "world-tour": return afterNpcs.Count >= 25 ? new LocalAchievementCareerWitness(afterNpcs.Count) : null;
                case "made-to-measure": return win && DeckGate() && CraftedDeckCount() >= 10 ? new LocalAchievementCareerWitness(CraftedDeckCount()) : null;
                case "welcome-to-legend": return Milestone("legend");
                case "among-the-hundred": return Milestone("legend:top-100");
                case "there-can-be-only-one": return Milestone("legend:1");
                default: throw new InvalidOperationException("Unknown achievement id: " + id);
            }
        }

        private static readonly string[] SupportedClasses = { "DEATHKNIGHT", "DEMONHUNTER", "DRUID", "HUNTER", "MAGE", "PALADIN", "PRIEST", "ROGUE", "SHAMAN", "WARLOCK", "WARRIOR" };
        private (int Health, int Armor, int Hand, int Deck) HumanTerminal() => terminal.Player1Id == Human
            ? (terminal.Player1Health, terminal.Player1Armor, terminal.Player1Hand, terminal.Player1Deck)
            : (terminal.Player2Health, terminal.Player2Armor, terminal.Player2Hand, terminal.Player2Deck);
        private int OpponentTerminalHealth() => terminal.Player1Id == Opponent ? terminal.Player1Health : terminal.Player2Health;
        private int HumanMaxHealth() => terminal.Player1Id == Human ? terminal.Player1MaxHealth : terminal.Player2MaxHealth;
        private LocalAchievementTerminalWitness TerminalWitness() => new LocalAchievementTerminalWitness(terminal.Sequence);
        private LocalAchievementThresholdWitness Threshold(long sequence, long value) => new LocalAchievementThresholdWitness(sequence, value);
        private bool ClassWin(string heroClass) => Won && pending.StartingHeroClass == heroClass;
        private bool NpcGate(bool legendOnly = false) => !string.IsNullOrEmpty(pending.QueuedNpcId)
            && (pending.QueuedNpcBand == "Legend" || !legendOnly && pending.QueuedNpcBand == "Diamond");
        private bool DeckGate(bool legendOnly = false) => pending.PersonalDeck && NpcGate(legendOnly) && Cards().Any()
            && Cards().All(x => x != null && x.Copies > 0 && !string.IsNullOrEmpty(x.BaseCardId));
        private IEnumerable<LocalAchievementDeckCard> Cards() => (pending.MainDeck ?? new List<LocalAchievementDeckCard>()).Concat(pending.Sideboards ?? new List<LocalAchievementDeckCard>());
        private IEnumerable<LocalAchievementDeckCard> MainCards() => pending.MainDeck ?? new List<LocalAchievementDeckCard>();
        private LocalAchievementDeckWitness DeckWitness() => new LocalAchievementDeckWitness(Cards().Select(x => LocalCardCatalog.CopyGroup(x.BaseCardId)));
        private HeroFatalFact OpponentFatal() => facts.OfType<HeroFatalFact>().LastOrDefault(x => x.HeroId == evidence.OpponentHeroId);
        private DamageResolvedHistoryFact FatalDamage(HeroFatalFact fatal) => fatal != null && fatal.FatalDamageSequence != 0 && damageBySequence.TryGetValue(fatal.FatalDamageSequence, out var damage) ? damage : null;
        private CombatStartedFact FatalCombat(HeroFatalFact fatal)
        {
            var damage = FatalDamage(fatal);
            return damage?.AttackId > 0 ? facts.OfType<CombatStartedFact>().SingleOrDefault(x => x.AttackId == damage.AttackId) : null;
        }
        private bool CreditedEnemyDeath(MinionDiedFact death)
        {
            if (death.ControllerId != Opponent || death.SourceControllerId != Human || death.SourceId == 0
                || death.Cause == HistoryDeathCause.None) return false;
            if (death.FatalDamageSequence == 0) return death.Cause == HistoryDeathCause.Destroy;
            if (!damageBySequence.TryGetValue(death.FatalDamageSequence, out var damage)) return false;
            if (damage.Cause != HistoryDamageCause.Combat) return true;
            return damage.AttackId > 0 && facts.OfType<CombatStartedFact>().Any(x =>
                x.AttackId == damage.AttackId && x.ControllerId == Human);
        }
        private LocalAchievementWitness SpellClear()
        {
            var bodies = facts.OfType<SpellBodyStartedFact>().Where(x => x.ControllerId == Human).ToArray();
            foreach (var body in bodies)
            {
                var cast = facts.OfType<SpellCastFact>().FirstOrDefault(x => x.CastId == body.CastId && x.ControllerId == Human
                    && x.CasterKind == HistoryCastKind.Player && x.Outcome == HistoryCastOutcome.Started);
                if (cast == null) continue;
                long nextBody = bodies.Where(x => x.CastId == body.CastId && x.Sequence > body.Sequence)
                    .Select(x => x.Sequence).DefaultIfEmpty(long.MaxValue).Min();
                var start = board.Before(body.Sequence).Where(x => x.ControllerId == Opponent).ToArray();
                if (start.Length != 7) continue;
                var ids = new HashSet<(int, long)>(start.Select(x => (x.EntityId, x.Incarnation)));
                var deathGroup = facts.OfType<MinionDiedFact>().Where(x => x.CastId == body.CastId && x.SourceId == body.SpellEntityId
                        && x.ResolutionId > 0
                        && x.Sequence > body.Sequence && x.Sequence < nextBody && ids.Contains((x.EntityId, x.Incarnation)))
                    .GroupBy(x => x.ResolutionId).FirstOrDefault(x => x.Select(y => (y.EntityId, y.Incarnation)).Distinct().Count() == 7);
                if (deathGroup == null) continue;
                long end = deathGroup.Max(x => x.Sequence);
                if (facts.OfType<MinionLeftPlayFact>().Any(x => x.Sequence > body.Sequence && x.Sequence <= end && ids.Contains((x.EntityId, x.Incarnation)))
                    || facts.OfType<ControlChangedFact>().Any(x => x.Sequence > body.Sequence && x.Sequence <= end && ids.Any(id => id.Item1 == x.EntityId))
                    || facts.OfType<MinionFormChangedFact>().Any(x => x.Sequence > body.Sequence && x.Sequence <= end && ids.Any(id => id.Item1 == x.OldEntityId))) continue;
                return new LocalAchievementResolutionWitness(end, deathGroup.Key, body.CastId, start.Select(x => x.EntityId));
            }
            return null;
        }

        private LocalAchievementWitness StolenLethal()
        {
            var fatal = OpponentFatal(); var combat = FatalCombat(fatal);
            if (combat == null || combat.AttackerType != CardType.MINION || combat.ControllerId != Human) return null;
            var actor = board.Before(combat.Sequence).SingleOrDefault(x => x.EntityId == combat.AttackerId && x.Incarnation == combat.AttackerIncarnation);
            return actor != null && actor.FirstControllerId == Opponent && actor.WasControlledByHuman
                ? new LocalAchievementAttackWitness(combat.Sequence, combat.AttackId, actor.EntityId, actor.Incarnation) : null;
        }

        private LocalAchievementWitness MutualDestruction()
        {
            if (evidence.Result != "Tied" || !evidence.NaturalDraw || HumanTerminal().Health > 0 || OpponentTerminalHealth() > 0) return null;
            var fatals = facts.OfType<HeroFatalFact>().Where(x => x.ResolutionId > 0).ToArray();
            var humanFatal = fatals.LastOrDefault(x => x.HeroId == evidence.HumanHeroId);
            var opponentFatal = fatals.LastOrDefault(x => x.HeroId == evidence.OpponentHeroId);
            return humanFatal != null && opponentFatal != null && humanFatal.ResolutionId == opponentFatal.ResolutionId
                ? new LocalAchievementResolutionWitness(Math.Max(humanFatal.Sequence, opponentFatal.Sequence), humanFatal.ResolutionId, 0,
                    new[] { evidence.HumanHeroId, evidence.OpponentHeroId }) : null;
        }

        private LocalAchievementWitness TurnStartWin(Func<TurnStartedFact, bool> predicate)
        {
            var turn = facts.OfType<TurnStartedFact>().LastOrDefault(x => x.ControllerId == Human && x.Turn == terminal.Turn && predicate(x));
            return turn == null ? null : new LocalAchievementTurnWitness(turn.Sequence, turn.Turn);
        }

        private LocalAchievementWitness HeroAttackLethal()
        {
            var fatal = OpponentFatal(); var combat = FatalCombat(fatal);
            return combat != null && combat.ControllerId == Human && combat.AttackerType == CardType.HERO
                ? new LocalAchievementAttackWitness(combat.Sequence, combat.AttackId, combat.AttackerId, 0) : null;
        }

        private LocalAchievementWitness Overkill()
        {
            var fatal = OpponentFatal(); var damage = FatalDamage(fatal);
            return damage != null && damage.SourceControllerId == Human
                && damage.Amount - damage.PreHitHealth - damage.ArmorDamage >= 30
                ? new LocalAchievementResolutionWitness(damage.Sequence, damage.ResolutionId, damage.CastId, new[] { damage.SourceId, damage.VictimId }) : null;
        }

        private LocalAchievementWitness HeroFiveTurnLethal()
        {
            var fatal = OpponentFatal(); var lethal = FatalCombat(fatal);
            if (lethal == null || lethal.AttackerType != CardType.HERO || lethal.ControllerId != Human) return null;
            int turns = facts.OfType<CombatStartedFact>().Where(x => x.ControllerId == Human && x.AttackerType == CardType.HERO).Select(x => x.Turn).Distinct().Count();
            return turns >= 5 ? new LocalAchievementAttackWitness(lethal.Sequence, lethal.AttackId, lethal.AttackerId, 0) : null;
        }

        private LocalAchievementWitness ManaLead()
        {
            int humanMana = 0, opposingMana = 0;
            foreach (var fact in facts)
            {
                if (fact is TurnStartedFact turn)
                {
                    if (turn.ControllerId == Human) { humanMana = turn.BaseMana; opposingMana = turn.OpposingBaseMana; }
                    else { opposingMana = turn.BaseMana; humanMana = turn.OpposingBaseMana; }
                }
                else if (fact is MaxManaChangedFact mana)
                {
                    if (mana.ControllerId == Human) humanMana = mana.NewMaximum; else if (mana.ControllerId == Opponent) opposingMana = mana.NewMaximum;
                }
                if (humanMana >= 10 && opposingMana <= 5) return Threshold(fact.Sequence, humanMana);
            }
            return null;
        }

        private LocalAchievementWitness StartingMinionSurvivalLethal(Func<EngineCard, bool> cardTest, int attack, string exactId, bool latestAwakening)
        {
            var fatal = OpponentFatal(); var combat = FatalCombat(fatal);
            if (combat == null || combat.ControllerId != Human || combat.AttackerType != CardType.MINION || combat.AttackDamage < attack) return null;
            var actor = board.Before(combat.Sequence).SingleOrDefault(x => x.EntityId == combat.AttackerId && x.Incarnation == combat.AttackerIncarnation);
            if (actor == null || !actor.StartedInDeck || actor.FormChanged || !cardTest(actor.Card) || exactId != null && actor.Card.Id != exactId) return null;
            long after = actor.EntrySequence;
            if (latestAwakening)
            {
                var awake = facts.OfType<MinionAwakenedFact>().LastOrDefault(x => x.EntityId == actor.EntityId && x.Incarnation == actor.Incarnation && x.Sequence < combat.Sequence);
                if (awake == null) return null;
                after = awake.Sequence;
            }
            return SurvivedOpposingTurn(actor.EntityId, actor.Incarnation, after, combat.Sequence)
                ? new LocalAchievementAttackWitness(combat.Sequence, combat.AttackId, actor.EntityId, actor.Incarnation) : null;
        }

        private bool SurvivedOpposingTurn(int entity, long incarnation, long after, long before)
        {
            foreach (var opposingStart in facts.OfType<TurnStartedFact>().Where(x => x.ControllerId == Opponent && x.Sequence > after && x.Sequence < before))
            {
                var atStart = board.Before(opposingStart.Sequence).Any(x => x.EntityId == entity && x.Incarnation == incarnation && x.ControllerId == Human);
                var humanStart = facts.OfType<TurnStartedFact>().FirstOrDefault(x => x.ControllerId == Human && x.Sequence > opposingStart.Sequence && x.Sequence < before);
                if (atStart && humanStart != null && board.Before(humanStart.Sequence).Any(x => x.EntityId == entity && x.Incarnation == incarnation && x.ControllerId == Human)) return true;
            }
            return false;
        }

        private LocalAchievementWitness TenSpellTurn()
        {
            var actions = facts.OfType<PlayerActionFact>().Where(x => x.ControllerId == Human && x.Kind == HistoryPlayerActionKind.PlayCard && x.Turn == terminal.Turn).ToArray();
            var plays = facts.OfType<CardPlayedFact>().Where(x => x.ControllerId == Human && x.CardType == CardType.SPELL && x.Turn == terminal.Turn).ToDictionary(x => x.PlayId);
            var accepted = actions.Where(x => x.RelatedPlayId != 0 && plays.ContainsKey(x.RelatedPlayId)).Select(x => x.RelatedPlayId).Distinct().ToArray();
            return accepted.Length >= 10 ? new LocalAchievementTurnWitness(actions.Last().Sequence, terminal.Turn) : null;
        }

        private LocalAchievementWitness RecruitLethal()
        {
            var fatal = OpponentFatal(); var combat = FatalCombat(fatal);
            if (combat == null || combat.ControllerId != Human || combat.AttackerType != CardType.MINION || combat.AttackDamage < 15) return null;
            var actor = board.Before(combat.Sequence).SingleOrDefault(x => x.EntityId == combat.AttackerId && x.Incarnation == combat.AttackerIncarnation);
            return actor != null && !actor.FormChanged && IsRecruit(actor.Card)
                ? new LocalAchievementAttackWitness(combat.Sequence, combat.AttackId, actor.EntityId, actor.Incarnation) : null;
        }

        private static bool IsRecruit(EngineCard card) => card != null && (card.Id == "CS2_101t" || card[(GameTag)3444] == 1);

        private LocalAchievementWitness PriestRecovery()
        {
            var changes = facts.OfType<HeroHealthChangedFact>().Where(x => x.ControllerId == Human).ToArray();
            foreach (var low in changes.Where(x => x.NewHealth <= 5))
            {
                int healed = 0;
                foreach (var change in changes.Where(x => x.Sequence > low.Sequence && x.Reason == HistoryHealthChangeReason.Heal && x.NewHealth > x.OldHealth))
                {
                    healed += change.NewHealth - change.OldHealth;
                    if (healed >= 25 && HumanTerminal().Health == HumanMaxHealth()) return Threshold(change.Sequence, healed);
                }
            }
            return null;
        }

        private LocalAchievementWitness FourCombos()
        {
            var group = facts.OfType<ComboActivatedFact>().Where(x => x.ControllerId == Human).GroupBy(x => x.Turn).FirstOrDefault(x => x.Select(y => y.PlayId).Distinct().Count() >= 4);
            return group == null ? null : new LocalAchievementTurnWitness(group.Max(x => x.Sequence), group.Key);
        }

        private LocalAchievementWitness SevenTotems()
        {
            var basics = new HashSet<string>(new[] { "CS2_050", "CS2_051", "CS2_052", "NEW1_009" }, StringComparer.Ordinal);
            var snapshot = board.Snapshots.FirstOrDefault(x => {
                var own = x.Actors.Where(a => a.ControllerId == Human && a.Card.IsRace(Race.TOTEM)).ToArray();
                return own.Length == 7 && basics.IsSubsetOf(own.Select(a => a.Card.Id));
            });
            return snapshot == null ? null : new LocalAchievementResolutionWitness(snapshot.Sequence, 0, 0, snapshot.Actors.Where(x => x.ControllerId == Human).Select(x => x.EntityId));
        }

        private LocalAchievementWitness SelfDamage()
        {
            var damage = facts.OfType<DamageResolvedHistoryFact>().Where(x => x.VictimId == evidence.HumanHeroId && x.SourceControllerId == Human
                && x.SourceId != 0 && (x.Cause == HistoryDamageCause.SpellOrEffect || x.Cause == HistoryDamageCause.HeroPower)).ToArray();
            return damage.Sum(x => x.Amount) >= 30 ? new LocalAchievementResolutionWitness(damage.Last().Sequence, damage.Last().ResolutionId, damage.Last().CastId, damage.Select(x => x.SourceId)) : null;
        }

        private LocalAchievementWitness OgreLethal() => StartingMinionSurvivalLethal(_ => true, 0, "TLC_253", true);

        private LocalAchievementWitness OneExpansion()
        {
            foreach (var group in MainCards().Where(x => x.CardSet != "CORE").GroupBy(x => x.CardSet, StringComparer.Ordinal))
                if (group.Sum(x => x.Copies) >= 20 && Cards().All(x => x.CardSet == group.Key || x.CardSet == "CORE")) return DeckWitness();
            return null;
        }

        private LocalAchievementWitness CounterLargeSpell()
        {
            var counter = facts.OfType<SpellCounteredFact>().FirstOrDefault(x => x.CasterControllerId == Opponent && x.CounterControllerId == Human && x.BaseCost >= 8);
            return counter == null ? null : new LocalAchievementResolutionWitness(counter.Sequence, counter.ResolutionId, counter.CastId, new[] { counter.SpellEntityId, counter.CounterSourceId });
        }

        private LocalAchievementWitness SixTypes()
        {
            var races = Enum.GetValues(typeof(Race)).Cast<Race>().Where(x => x != Race.INVALID && x != Race.ALL).ToArray();
            foreach (var snapshot in board.Snapshots)
            {
                var actors = snapshot.Actors.Where(x => x.ControllerId == Human).ToArray();
                if (CanAssign(actors, races, 0, new HashSet<Race>(), 6)) return new LocalAchievementResolutionWitness(snapshot.Sequence, 0, 0, actors.Select(x => x.EntityId));
            }
            return null;
        }

        private static bool CanAssign(BoardActor[] actors, Race[] races, int index, HashSet<Race> used, int target)
        {
            if (used.Count >= target) return true;
            if (index >= actors.Length || actors.Length - index < target - used.Count) return false;
            if (CanAssign(actors, races, index + 1, used, target)) return true;
            foreach (var race in races.Where(x => !used.Contains(x) && actors[index].Card.IsRace(x)))
            { used.Add(race); if (CanAssign(actors, races, index + 1, used, target)) return true; used.Remove(race); }
            return false;
        }

        private LocalAchievementWitness SevenFamily()
        {
            var races = Enum.GetValues(typeof(Race)).Cast<Race>().Where(x => x != Race.INVALID && x != Race.ALL);
            foreach (var snapshot in board.Snapshots)
            {
                var own = snapshot.Actors.Where(x => x.ControllerId == Human).ToArray();
                foreach (var race in races)
                {
                    var family = own.Where(x => x.Card.IsRace(race)).GroupBy(x => LocalCardCatalog.CopyGroup(x.Card.Id), StringComparer.Ordinal).Select(x => x.First()).ToArray();
                    if (family.Length >= 7) return new LocalAchievementResolutionWitness(snapshot.Sequence, 0, 0, family.Take(7).Select(x => x.EntityId));
                }
            }
            return null;
        }

        private LocalAchievementWitness TopdeckLethal()
        {
            var fatal = OpponentFatal(); var damage = FatalDamage(fatal);
            if (damage == null || damage.SourceControllerId != Human || damage.SourceKind != CardType.SPELL || damage.CastId == 0) return null;
            var play = facts.OfType<CardPlayedFact>().LastOrDefault(x => x.EntityId == damage.SourceId && x.ControllerId == Human && x.CardType == CardType.SPELL && x.Sequence < damage.Sequence);
            if (play == null) return null;
            var turn = facts.OfType<TurnStartedFact>().LastOrDefault(x => x.ControllerId == Human && x.Turn == play.Turn && x.Sequence < play.Sequence);
            var draw = facts.OfType<HandEnteredFact>().SingleOrDefault(x => x.ControllerId == Human && x.EntityId == play.EntityId && x.EntryKind == HistoryHandEntryKind.TurnStartDraw && x.Sequence > turn?.Sequence && x.Sequence < play.Sequence);
            if (turn == null || turn.HandCount != 0 || draw == null) return null;
            if (facts.OfType<HandEnteredFact>().Any(x => x.ControllerId == Human && x.Sequence > draw.Sequence && x.Sequence < play.Sequence
                && (x.EntryKind == HistoryHandEntryKind.Draw || x.EntryKind == HistoryHandEntryKind.TurnStartDraw))) return null;
            var first = facts.OfType<PlayerActionFact>().FirstOrDefault(x => x.ControllerId == Human && x.Turn == play.Turn && x.Sequence > draw.Sequence);
            return first != null && first.Kind == HistoryPlayerActionKind.PlayCard && first.RelatedPlayId == play.PlayId
                ? new LocalAchievementResolutionWitness(damage.Sequence, damage.ResolutionId, damage.CastId, new[] { play.EntityId }) : null;
        }

        private LocalAchievementWitness ThreeStolen()
        {
            var snapshot = board.Snapshots.FirstOrDefault(x => x.Actors.Count(a => a.ControllerId == Human && a.FirstControllerId == Opponent && a.WasControlledByHuman) >= 3);
            return snapshot == null ? null : new LocalAchievementResolutionWitness(snapshot.Sequence, 0, 0,
                snapshot.Actors.Where(a => a.ControllerId == Human && a.FirstControllerId == Opponent && a.WasControlledByHuman).Take(3).Select(a => a.EntityId));
        }

        private LocalAchievementWitness PerTurnCount<T>(Func<T, bool> predicate, int count) where T : HistoryFact
        {
            var group = facts.OfType<T>().Where(predicate).GroupBy(x => x.Turn).FirstOrDefault(x => x.Count() >= count);
            return group == null ? null : new LocalAchievementTurnWitness(group.Max(x => x.Sequence), group.Key);
        }

        private LocalAchievementWitness FriendlyEffectDeaths()
        {
            var eligible = facts.OfType<MinionDiedFact>().Where(x => x.ControllerId == Human && x.SourceControllerId == Human && x.SourceId != 0).Where(x => {
                if (x.FatalDamageSequence == 0) return x.Cause == HistoryDeathCause.Destroy;
                return damageBySequence.TryGetValue(x.FatalDamageSequence, out var damage) && damage.Cause != HistoryDamageCause.Combat;
            });
            var group = eligible.GroupBy(x => x.Turn).FirstOrDefault(x => x.Count() >= 7);
            return group == null ? null : new LocalAchievementTurnWitness(group.Max(x => x.Sequence), group.Key);
        }

        private LocalAchievementWitness FreezeFive()
        {
            var bodies = facts.OfType<SpellBodyStartedFact>().Where(x => x.ControllerId == Human).ToArray();
            foreach (var body in bodies)
            {
                var cast = facts.OfType<SpellCastFact>().FirstOrDefault(x => x.CastId == body.CastId && x.ControllerId == Human
                    && x.CasterKind == HistoryCastKind.Player && x.Outcome == HistoryCastOutcome.Started);
                if (cast == null) continue;
                long nextBody = bodies.Where(x => x.CastId == body.CastId && x.Sequence > body.Sequence)
                    .Select(x => x.Sequence).DefaultIfEmpty(long.MaxValue).Min();
                var frozen = facts.OfType<KeywordAppliedFact>().Where(x => x.CastId == body.CastId && x.SourceId == body.SpellEntityId
                        && x.ResolutionId > 0
                        && x.Sequence > body.Sequence && x.Sequence < nextBody && x.Keyword == HistoryKeyword.Frozen
                        && x.ChangedFromFalse && x.ControllerId == Opponent)
                    .GroupBy(x => x.ResolutionId).FirstOrDefault(x => x.Select(y => y.TargetId).Distinct().Count() >= 5);
                if (frozen != null && body.Turn == terminal.Turn) return new LocalAchievementResolutionWitness(
                    frozen.Max(x => x.Sequence), frozen.Key, body.CastId, frozen.Select(x => x.TargetId).Distinct());
            }
            return null;
        }

        private LocalAchievementWitness DeathrattleEight()
        {
            var group = facts.OfType<DeathrattleResolvedFact>().Where(x => x.ControllerId == Human).GroupBy(x => x.Turn)
                .FirstOrDefault(x => x.Count() >= 8 && x.Select(y => y.EntityId).Distinct().Count() >= 4);
            return group == null ? null : new LocalAchievementTurnWitness(group.Max(x => x.Sequence), group.Key);
        }

        private LocalAchievementWitness HeroPowerDamage()
        {
            var damage = facts.OfType<DamageResolvedHistoryFact>().Where(x => x.SourceControllerId == Human && x.VictimId == evidence.OpponentHeroId && x.Cause == HistoryDamageCause.HeroPower).ToArray();
            return damage.Sum(x => x.Amount) >= 20 ? new LocalAchievementResolutionWitness(damage.Last().Sequence, damage.Last().ResolutionId, 0, damage.Select(x => x.SourceId)) : null;
        }

        private LocalAchievementWitness OneAttackExactLethal()
        {
            var fatal = OpponentFatal(); var damage = FatalDamage(fatal); var combat = FatalCombat(fatal);
            return combat != null && damage != null && combat.ControllerId == Human && combat.AttackerType == CardType.MINION
                && combat.AttackDamage == 1 && damage.Amount == combat.TargetPreHitHealth + combat.TargetPreHitArmor
                ? new LocalAchievementAttackWitness(combat.Sequence, combat.AttackId, combat.AttackerId, combat.AttackerIncarnation) : null;
        }

        private LocalAchievementWitness RebornLethal()
        {
            var fatal = OpponentFatal(); var combat = FatalCombat(fatal);
            if (combat == null || combat.ControllerId != Human || combat.AttackerType != CardType.MINION) return null;
            var reborn = facts.OfType<MinionRebornFact>().LastOrDefault(x => x.ReturnedEntityId == combat.AttackerId && x.ReturnedIncarnation == combat.AttackerIncarnation && x.ControllerId == Human);
            if (reborn == null || facts.OfType<MinionFormChangedFact>().Any(x => x.Sequence > reborn.Sequence && x.Sequence < combat.Sequence && x.OldEntityId == reborn.ReturnedEntityId)) return null;
            return SurvivedOpposingTurn(reborn.ReturnedEntityId, reborn.ReturnedIncarnation, reborn.Sequence, combat.Sequence)
                ? new LocalAchievementAttackWitness(combat.Sequence, combat.AttackId, combat.AttackerId, combat.AttackerIncarnation) : null;
        }

        private LocalAchievementWitness BurnThree()
        {
            var group = facts.OfType<CardBurnedFact>().Where(x => x.ControllerId == Opponent && x.SourceControllerId == Human && x.SourceId != 0 && x.Reason == HistoryBurnReason.FullHand)
                .GroupBy(x => x.Turn).FirstOrDefault(x => x.Count() >= 3);
            return group == null ? null : new LocalAchievementTurnWitness(group.Max(x => x.Sequence), group.Key);
        }

        private LocalAchievementWitness ExtraTurnWin()
        {
            var turn = facts.OfType<ExtraTurnStartedFact>().LastOrDefault(x => x.ControllerId == Human && x.Turn == terminal.Turn);
            return turn == null ? null : new LocalAchievementTurnWitness(turn.Sequence, turn.Turn);
        }

        private LocalAchievementWitness StolenSpellLethal()
        {
            var fatal = OpponentFatal(); var damage = FatalDamage(fatal);
            if (damage == null || damage.SourceControllerId != Human || damage.SourceKind != CardType.SPELL || damage.CastId == 0) return null;
            var transfer = facts.OfType<CardTransferredFact>().LastOrDefault(x => x.EntityId == damage.SourceId && x.ControllerId == Human
                && x.FromControllerId == Opponent && (x.FromZone == EngineZone.HAND || x.FromZone == EngineZone.DECK) && x.CardType == CardType.SPELL);
            return transfer == null ? null : new LocalAchievementResolutionWitness(damage.Sequence, damage.ResolutionId, damage.CastId, new[] { damage.SourceId });
        }

        private int CraftedDeckCount()
        {
            var crafted = new HashSet<string>(pending.CraftedAndOwnedBaseCardIds ?? new List<string>(), StringComparer.Ordinal);
            return Cards().Select(x => LocalCardCatalog.CopyGroup(x.BaseCardId)).Where(crafted.Contains).Distinct(StringComparer.Ordinal).Count();
        }

        private LocalAchievementWitness Milestone(string id) => ledger.MilestoneIds.Contains(id)
            ? new LocalAchievementCareerWitness(1, id) : null;
    }

    private sealed class BoardActor
    {
        internal int EntityId, ControllerId, FirstControllerId;
        internal long Incarnation, EntrySequence;
        internal EngineCard Card;
        internal bool StartedInDeck, WasControlledByHuman, FormChanged;
        internal BoardActor Copy() => (BoardActor)MemberwiseClone();
    }

    private sealed class BoardSnapshot
    {
        internal long Sequence { get; }
        internal IReadOnlyList<BoardActor> Actors { get; }
        internal BoardSnapshot(long sequence, IEnumerable<BoardActor> actors)
        { Sequence = sequence; Actors = Array.AsReadOnly(actors.Select(x => x.Copy()).ToArray()); }
    }

    private sealed class BoardTimeline
    {
        internal IReadOnlyList<BoardSnapshot> Snapshots { get; }
        internal BoardTimeline(IEnumerable<HistoryFact> facts, int humanControllerId)
        {
            var actors = new Dictionary<int, BoardActor>(); var snapshots = new List<BoardSnapshot> { new BoardSnapshot(0, actors.Values) };
            foreach (var fact in facts)
            {
                bool changed = true;
                if (fact is MinionSummonedFact summon)
                    actors[summon.EntityId] = new BoardActor { EntityId = summon.EntityId, Incarnation = summon.Incarnation,
                        ControllerId = summon.ControllerId, FirstControllerId = summon.ControllerId, EntrySequence = summon.Sequence,
                        Card = summon.Definition.Materialize(), StartedInDeck = summon.OriginKnown && summon.StartedInDeck };
                else if (fact is ControlChangedFact control && actors.TryGetValue(control.EntityId, out var controlled))
                { controlled.ControllerId = control.ToControllerId; controlled.Incarnation = control.ToIncarnation; controlled.WasControlledByHuman |= control.ToControllerId == humanControllerId; }
                else if (fact is MinionFormChangedFact form && actors.TryGetValue(form.OldEntityId, out var transformed))
                {
                    actors.Remove(form.OldEntityId);
                    if (form.OldEntityId == form.NewEntityId)
                    { transformed.Incarnation = form.NewIncarnation; transformed.Card = form.NewDefinition.Materialize(); transformed.FormChanged = true; actors[form.NewEntityId] = transformed; }
                    else actors[form.NewEntityId] = new BoardActor { EntityId = form.NewEntityId, Incarnation = form.NewIncarnation,
                        ControllerId = fact.ControllerId, FirstControllerId = fact.ControllerId, EntrySequence = fact.Sequence,
                        Card = form.NewDefinition.Materialize(), FormChanged = true };
                }
                else if (fact is MinionDiedFact died) actors.Remove(died.EntityId);
                else if (fact is MinionLeftPlayFact left) actors.Remove(left.EntityId);
                else changed = false;
                if (changed) snapshots.Add(new BoardSnapshot(fact.Sequence, actors.Values));
            }
            Snapshots = Array.AsReadOnly(snapshots.ToArray());
        }
        internal IReadOnlyList<BoardActor> Before(long sequence) => Snapshots.Last(x => x.Sequence < sequence).Actors;
    }
#endif
}
