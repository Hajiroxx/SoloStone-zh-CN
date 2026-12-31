using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

internal enum LocalTierRewardTileKind { Pack, CardBack, RandomCard }
internal sealed class LocalTierRewardTile
{
    internal LocalTierRewardTileKind Kind;
    internal int Id, Count;
    internal string Rarity;
}
internal sealed class LocalTierRewardPlan
{
    // Header is the full sentence for popups; Title/Subtitle split it for the native ribbon without repeating the name.
    internal string MilestoneId, Header, Title, Subtitle;
    internal List<LocalTierRewardTile> Tiles = new List<LocalTierRewardTile>();
    internal List<string> Captions = new List<string>();
    internal static string CraftText(string rarity, int count)
    {
        string quality = rarity switch { "COMMON" => "普通", "RARE" => "稀有", "EPIC" => "史诗", "LEGENDARY" => "传说", _ => "" };
        return "可制作任意" + count + "张" + quality + "卡牌";
    }

    internal static IReadOnlyList<LocalTierRewardPlan> Build(IReadOnlyList<LocalTierReward> rewards,
        Func<string, string> recipeName, Func<int, bool> isRealCardBack, Func<string, string> challengerName = null)
    {
        if (rewards == null) throw new ArgumentNullException(nameof(rewards));
        if (isRealCardBack == null) throw new ArgumentNullException(nameof(isRealCardBack));
        var plans = new List<LocalTierRewardPlan>();
        foreach (var reward in rewards)
        {
            string name = LocalLadderMilestones.DisplayName(reward.MilestoneId);
            string beat = string.IsNullOrEmpty(reward.OpponentName) ? null
                : (reward.MilestoneId == "legend:1" ? "你击败了上任榜首 " : "你击败了 ") + reward.OpponentName;
            var plan = new LocalTierRewardPlan { MilestoneId = reward.MilestoneId, Title = name, Subtitle = beat,
                Header = beat == null ? "成功晋级" + name : beat + "，晋级" + name };
            if (reward.MilestoneId == "floor:diamond-5")
            {
                const string wall = "从这里开始，每一场都是硬仗。";
                plan.Header += "\n" + wall;
                plan.Subtitle = beat == null ? wall : beat + "\n" + wall;
            }
            var challengers = new List<string>();
            foreach (var grant in reward.Grants)
            {
                if (grant.Count <= 0) throw new ArgumentException("Milestone grant count must be positive.", nameof(rewards));
                switch (grant.Kind)
                {
                    case LocalTierGrantKind.Pack:
                        plan.Tiles.Add(new LocalTierRewardTile { Kind = LocalTierRewardTileKind.Pack,
                            Id = FairPackRules.NativeBoosterId(grant.Ref), Count = grant.Count });
                        break;
                    case LocalTierGrantKind.Gold:
                        plan.Captions.Add(grant.Count + " 枚金币"); break;
                    case LocalTierGrantKind.Token:
                        if (!new[] { "COMMON", "RARE", "EPIC", "LEGENDARY" }.Contains(grant.Ref))
                            throw new ArgumentException("Unknown milestone token rarity.", nameof(rewards));
                        plan.Tiles.Add(new LocalTierRewardTile { Kind = LocalTierRewardTileKind.RandomCard,
                            Rarity = grant.Ref, Count = grant.Count });
                        plan.Captions.Add(CraftText(grant.Ref, grant.Count));
                        break;
                    case LocalTierGrantKind.CardBack:
                        if (!int.TryParse(grant.Ref, NumberStyles.None, CultureInfo.InvariantCulture, out int back))
                            throw new ArgumentException("Invalid milestone card back id.", nameof(rewards));
                        if (isRealCardBack(back))
                            plan.Tiles.Add(new LocalTierRewardTile { Kind = LocalTierRewardTileKind.CardBack, Id = back, Count = grant.Count });
                        else plan.Captions.Add("新卡背：" + (name));
                        break;
                    case LocalTierGrantKind.DeckKit:
                        plan.Captions.Add("套牌礼包：前往商店领取一套成品套牌"); break;
                    case LocalTierGrantKind.Trophy:
                        plan.Captions.Add("奖杯：" + (grant.Ref == "trophy:legend-1" ? "传说第1名" : "传说")); break;
                    case LocalTierGrantKind.LegendDeck:
                        plan.Captions.Add(grant.Ref == "Legacy" ? "传说套牌：可领取旧版奖励" : "已保存传说套牌"); break;
                    case LocalTierGrantKind.Recipe:
                        plan.Captions.Add("套牌配方：" + (recipeName?.Invoke(grant.Ref) ?? grant.Ref)); break;
                    case LocalTierGrantKind.Challengers:
                        challengers.Add(challengerName?.Invoke(grant.Ref) ?? grant.Ref); break;
                    default: throw new ArgumentException("Unknown milestone grant kind.", nameof(rewards));
                }
            }
            if (challengers.Count > 0) plan.Captions.Add("新挑战者：" + string.Join("、", challengers));
            plans.Add(plan);
        }
        return plans;
    }
}
