using System.Collections.Generic;
using System.Linq;
// #57 hidden starter decks (owner 2026-10-28): copy and test-control ids. Pure text, so test-control checks it on the Mac.
internal static class NativeStarterText
{
    // Native tray delete of a Core or Classic starter loaner hides it for this save; the native confirm says so.
    internal const string HideHeader = "Hide Starter Deck";
    internal const string HideBody = "Hide this starter deck? Its cards and your class progress stay. You can restore starter decks in Options > SoloStone Options.";
    // Native Options button (a rare fallback), shown only while this save hides at least one starter.
    internal const string OptionsObject = "SoloStoneRestoreStarters", OptionsLabel = "Restore Starter Decks", OptionsId = "options.restore-starters";
    internal const string RestorePopupId = "LOCAL_SOLOSTONE_RESTORE_STARTERS";
    internal const string RestoreHeader = "Restore Starter Decks"; // Title case like the hide confirm: the native header plate squeezes capitals.
    internal const string RestoreBody = "Show every hidden starter deck again? They return to your deck list the next time SoloStone starts.";
    internal const string RestoreLabel = "RESTORE", CancelLabel = "CANCEL";
    internal const string ConfirmId = "starters.restore", CancelId = "starters.cancel";
    internal static string DeleteButtonId(long deckId) => "deck:" + deckId + ".delete";

    internal static string DialogButtonId(string popupId, string button) =>
        popupId != RestorePopupId ? null : button == "confirm" ? ConfirmId : button == "cancel" ? CancelId : null;
}

// #87: a saved Standard deck that still holds Wild (Classic/Basic) cards. Shown when Play is pressed on such a deck.
internal static class NativeStandardText
{
    internal const string WildDeckHeader = "Wild Cards";
    internal const string FormatDeckHeader = "Not a Standard Deck";
    internal static string FormatDeckBody(string format) =>
        "这是一个" + format + "卡组。这个版本的 SoloStone 只支持标准卡组。";
    internal const int NamedCards = 6;
    internal static string WildDeckBody(IReadOnlyList<string> ids)
    {
        var names = ids.Take(NamedCards).Select(CardName).ToList();
        if (ids.Count > NamedCards) names.Add("以及另外 " + (ids.Count - NamedCards) + " 张");
        return "这个卡组包含不在标准模式中的卡牌：" + string.Join(", ", names)
            + "。请编辑卡组并替换这些卡牌后再进行游戏。";
    }
    private static string CardName(string id)
    {
        try { return SabberStoneCore.Model.Cards.FromId(id)?.Name ?? id; }
        catch (KeyNotFoundException) { return id; }
    }
}
