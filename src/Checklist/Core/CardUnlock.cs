using System;
using System.Collections.Generic;

namespace Checklist.Core;

/// <summary>
/// Reads the effect row behind a Survival Planning card that unlocks recipes: its first text value says which kind
/// ("Production" for the workbench, "Cooking" for the stove) and its second lists the recipe ids ("305;337").
/// </summary>
public static class CardUnlock
{
    public const string EffectName = "Buff/UnlockCraftRecipe";

    private const string CookingKind = "Cooking";
    private const string CraftingKind = "Production";

    public static CardRow? Read(string cardName, string? kind, string? recipes)
    {
        var isCooking = string.Equals(kind, CookingKind, StringComparison.OrdinalIgnoreCase);

        if (!isCooking && !string.Equals(kind, CraftingKind, StringComparison.OrdinalIgnoreCase)) return null;

        var ids = new List<int>();

        foreach (var part in (recipes ?? "").Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(part.Trim(), out var id) && id > 0) ids.Add(id);
        }

        return ids.Count == 0 || string.IsNullOrWhiteSpace(cardName) ? null : new CardRow(cardName, isCooking, ids.ToArray());
    }
}
