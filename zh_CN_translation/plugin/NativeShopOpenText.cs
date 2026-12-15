internal static class NativeShopOpenText
{
    internal const string PackRevealPopupId = "solostone-pack-reveal-pending";
    internal const string PackRevealOkId = "packs.pending.okay";

    internal static string DialogButtonId(string popupId, string button) =>
        popupId == PackRevealPopupId && button == "okay" ? PackRevealOkId : null;

    internal static (string Id, string Header, string Text)? OpenBlocker(bool packRevealPending) =>
        packRevealPending ? (PackRevealPopupId, "尚未开完的卡牌包",
            "上次开包时游戏提前关闭，卡牌已加入你的收藏。\n\n" +
            "进入开包界面并拖动卡牌包即可再次查看，随后点击“完成”。") : null;
}
