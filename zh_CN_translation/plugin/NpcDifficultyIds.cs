using System;
using System.Collections.Generic;
using System.Linq;

// NPC difficulty ids and copy (owner 2026-11-15), dependency-free so the save code and every suite that links LocalProfile can
// read them; the tuning lives in Npc/World/NpcDifficulty.cs. A save stores the id (LocalProfileData.NpcDifficulty, absent = Hard,
// every save made before the setting); each match stamps the level it was played on (LocalMatchRecord.NpcDifficulty).
public static class NpcDifficultyIds
{
    public const string Easy = "easy", Medium = "medium", Hard = "hard", Extreme = "extreme";
    // Display order. Extreme is shown, locked ("coming later").
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[] { Easy, Medium, Hard, Extreme });
    public const string Default = Hard;          // saves without the field
    public const string NewSaveDefault = Medium;  // the Create save form's starting choice

    public static bool IsKnown(string id) => id != null && All.Contains(id);
    public static bool IsLocked(string id) => id == Extreme;
    public static bool IsSelectable(string id) => IsKnown(id) && !IsLocked(id);
    // null = Default; an unknown id throws (a save naming one is refused, never silently changed).
    public static string Resolve(string id)
    {
        if (id == null) return Default;
        if (!IsKnown(id)) throw new InvalidOperationException("Unknown NPC difficulty: " + id);
        return id;
    }

    public static string Name(string id)
    {
        switch (Resolve(id))
        {
            case Easy: return "简单";
            case Medium: return "中等";
            case Hard: return "困难";
            default: return "极难";
        }
    }

    // One line per row on the save and Options pages.
    public static string Summary(string id)
    {
        switch (Resolve(id))
        {
            case Easy: return "休闲：更弱的卡组和新人对手";
            case Medium: return "均衡：比完整天梯低一档";
            case Hard: return "完整天梯：强力卡组、精明的对手";
            default: return "即将推出";
        }
    }
}
