using System.Collections.Generic;

// Card chips: small labels the match overlays put on cards (NativeCardChips finds the facts and draws them). Pure: no Unity or
// engine types, so the launcher tests run it.
// Under each card in the opponent's hand, a letter and the round it came: T drawn at the start of a turn, D drawn by a card, C created,
// R returned to hand; K kept and M got in the mulligan; Coin. Its colour says how, red when it is Temporary. On a hero power: how many times it was Imbued. On a
// quest, sidequest or other counter beside a hero: its progress. Hovering a chip shows its detail.
internal enum HandOrigin { Kept, Mulligan, Coin, Drawn, Created, Returned, Other }

// What the player has seen of one card in the opponent's hand.
internal sealed class HandFacts
{
    internal HandOrigin Origin;
    // The game turn it entered the hand (both players' turns count); 0 for the opening hand.
    internal int Turn;
    // The card that drew, created or returned it, when the player saw that card; else null.
    internal string Source;
    // The card itself, when the player saw it before it went to hand (a returned minion); else null.
    internal string Known;
    internal bool Temporary;
}

internal enum ChipTag { Created, Drawn, Returned, Temporary }

internal sealed class Chip
{
    internal string Label;
    internal IReadOnlyList<ChipTag> Tags = new ChipTag[0];
    internal string Detail;
}

internal static class CardChips
{
    // A game turn as both players count it: turn 1 and 2 are the first round, and so on.
    internal static int Round(int turn) => turn <= 0 ? 0 : (turn + 1) / 2;

    internal static string TagText(ChipTag tag) =>
        tag == ChipTag.Created ? "生成" : tag == ChipTag.Drawn ? "抽取" : tag == ChipTag.Returned ? "回手" : "临时";

    internal static Chip Hand(HandFacts card)
    {
        if (card == null) return null;
        var tags = new List<ChipTag>();
        var lines = new List<string>();
        string when = card.Turn > 0 ? "第 " + Round(card.Turn) + " 回合" : "对局开始时";
        // One letter for how, then the round: T3 drawn at the start of their turn 3, D drawn by a card, C created, R returned.
        int round = Round(card.Turn);
        string label = "回" + round;
        string by = card.Source == null ? "" : "（来源：" + card.Source + "）";
        switch (card.Origin)
        {
            case HandOrigin.Kept: label = "留"; lines.Add("起手保留的卡牌。"); break;
            case HandOrigin.Mulligan: label = "换"; lines.Add("起手换入的卡牌。"); break;
            case HandOrigin.Coin: label = "硬币"; lines.Add("后手获得的幸运币。"); break;
            case HandOrigin.Drawn:
                if (card.Source != null) { tags.Add(ChipTag.Drawn); label = "抽" + round; }
                lines.Add(when + "抽取" + by + "。");
                break;
            case HandOrigin.Created: tags.Add(ChipTag.Created); label = "生" + round; lines.Add(when + "生成" + by + "。"); break;
            case HandOrigin.Returned:
                tags.Add(ChipTag.Returned); label = "返" + round;
                lines.Add(when + "返回手牌" + by + "。");
                if (card.Known != null) lines.Add("已知卡牌：" + card.Known + "。");
                break;
            default: lines.Add(when + "加入手牌" + by + "。"); break;
        }
        if (card.Temporary) { tags.Add(ChipTag.Temporary); lines.Add("临时卡牌，回合结束时离开手牌。"); }
        return new Chip { Label = label, Tags = tags, Detail = string.Join("\n", lines) };
    }

    internal static Chip HeroPower(int imbued) => imbued <= 0 ? null
        : new Chip { Label = "灌注 " + imbued, Detail = "英雄技能已灌注 " + imbued + " 次" };

    internal static Chip Quest(string name, int progress, int total) => total <= 0 ? null
        : new Chip { Label = progress + "/" + total, Detail = (string.IsNullOrEmpty(name) ? "进度" : name) + "：" + progress + "/" + total + "。" };

    // One line for the log: the chips by entity, in entity order.
    internal static string Summary(IDictionary<int, Chip> chips)
    {
        var ids = new List<int>(chips.Keys);
        ids.Sort();
        var parts = new List<string>();
        foreach (int id in ids)
        {
            var chip = chips[id];
            string tags = "";
            foreach (var tag in chip.Tags) tags += "+" + TagText(tag);
            parts.Add(id + ":" + chip.Label + tags);
        }
        return string.Join(" ", parts);
    }
}
