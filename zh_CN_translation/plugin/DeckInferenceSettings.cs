using BepInEx.Configuration;

// Global, like Turn Timer. Matches read it once when they begin; a failed save restores the previous value.
internal sealed class DeckInferenceSettings
{
    private readonly ConfigFile file;
    private readonly ConfigEntry<bool> enabled;
    internal bool Enabled => enabled.Value;

    internal DeckInferenceSettings(ConfigFile file)
    {
        this.file = file;
        enabled = file.Bind("Gameplay", "NpcDeckInference", false,
            "实验性功能：对手会根据你已打出的卡牌来推测你的卡组，而不是假设你用的是该职业的典型卡组。仅使用公开信息。从下一场对局开始生效。默认关闭。也可在「选项 > SoloStone 选项」中设置。");
    }

    internal void Set(bool value)
    {
        bool previous = Enabled, automatic = file.SaveOnConfigSet;
        try
        {
            file.SaveOnConfigSet = false;
            enabled.Value = value;
            try { file.Save(); }
            catch { enabled.Value = previous; throw; }
        }
        finally { file.SaveOnConfigSet = automatic; }
    }
}
