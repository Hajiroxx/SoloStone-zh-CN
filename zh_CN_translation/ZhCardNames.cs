using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Pure display lookup. Never replace engine names, keys, ids, or stored rank labels.
internal static class ZhCardNames
{
    private static readonly Lazy<Dictionary<string,string>> Names = new Lazy<Dictionary<string,string>>(Load);
    private static Dictionary<string,string> Load()
    {
        var map = new Dictionary<string,string>(StringComparer.Ordinal);
        using (var stream = typeof(ZhCardNames).Assembly.GetManifestResourceStream("SoloStone.ZhNames.tsv"))
        {
            if (stream == null) return map;
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int pos = line.IndexOf('\t');
                    if (pos > 0 && pos + 1 < line.Length) map[line.Substring(0,pos)] = line.Substring(pos+1);
                }
            }
        }
        return map;
    }
    internal static bool Chinese(string value)
    {
        if (value != null) foreach (char c in value) if (c >= '\u3400' && c <= '\u9fff') return true;
        return false;
    }
    internal static string Get(string id, string fallback)
    {
        if (Chinese(fallback)) return fallback;
        if (!string.IsNullOrEmpty(id) && Names.Value.TryGetValue(id, out string text)) return text;
        return string.IsNullOrWhiteSpace(fallback) ? id ?? "" : fallback;
    }
    internal static string Rank(string rank) => rank == null ? "" : rank.Replace("Bronze","青铜")
        .Replace("Silver","白银").Replace("Gold","黄金").Replace("Platinum","白金")
        .Replace("Diamond","钻石").Replace("Legend","传说");
    internal static string Hero(string hero) => hero switch {
        "HERO_01" => "战士", "HERO_02" => "萨满祭司", "HERO_03" => "潜行者", "HERO_04" => "圣骑士",
        "HERO_05" => "猎人", "HERO_06" => "德鲁伊", "HERO_07" => "术士", "HERO_08" => "法师",
        "HERO_09" => "牧师", "HERO_10" => "恶魔猎手", "HERO_11" => "死亡骑士", _ => "职业"
    };
}
