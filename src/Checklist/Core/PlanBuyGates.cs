using System.Collections.Generic;

namespace Checklist.Core;

/// <summary>
/// Reads the FurniturePlanBuyGate global setting the way the game's EnsureFurniturePlanBuyGateParsed does. Entries are
/// split by ';', each is "track:level:id|id", and a later entry for a recipe replaces an earlier one. The track is the
/// game's Furniture Planning track, turned into a proficiency by FurniturePlanTrackToProficiency.
/// </summary>
public static class PlanBuyGates
{
    public const string SettingKey = "FurniturePlanBuyGate";

    public static Dictionary<int, BuyGate> Read(string? setting)
    {
        var gates = new Dictionary<int, BuyGate>();

        foreach (var entry in (setting ?? "").Split(';'))
        {
            var parts = entry.Split(':');

            if (parts.Length != 3 || !int.TryParse(parts[0], out var track) || TrackSkill(track) is not { } skill) continue;

            if (!int.TryParse(parts[1], out var level) || level <= 0) continue;

            foreach (var id in parts[2].Split('|'))
            {
                if (int.TryParse(id, out var recipe) && recipe > 0) gates[recipe] = new BuyGate(skill, level);
            }
        }

        return gates;
    }

    /// <summary>Track 3 is a proficiency the guide has no name for and no table uses it, so it is left out.</summary>
    private static Skill? TrackSkill(int track) => track switch
    {
        1 => Skill.Crafting,
        2 => Skill.Planting,
        4 => Skill.Defense,
        5 => Skill.Trapping,
        _ => null,
    };
}
