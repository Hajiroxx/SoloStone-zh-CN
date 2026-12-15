using BepInEx.Configuration;

// Global, like Turn Timer and Handheld UI. Applies the moment it is set; a failed save restores the previous value.
internal sealed class FpsCounterSettings
{
    private readonly ConfigFile file;
    private readonly ConfigEntry<bool> enabled;
    internal bool Enabled => enabled.Value;

    internal FpsCounterSettings(ConfigFile file)
    {
        this.file = file;
        enabled = file.Bind("Display", "FpsCounter", false,
            "在屏幕角落显示帧率，每半秒取一次平均值。立即生效。默认关闭。也可在「选项 > SoloStone 选项」中设置。");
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
