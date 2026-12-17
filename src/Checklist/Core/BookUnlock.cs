using System;
using System.Collections.Generic;

namespace Checklist.Core;

/// <summary>
/// Reads the effect row behind a recipe book, the way the game's AE_ReadUnlockBook does: the first text value says
/// which kind ("Production" unlocks workbench recipes, "Cooking" unlocks cooking recipes, "CookingShow" only shows
/// them) and the second lists the recipe ids ("370;371"). Books of Survival Planning cards ("Talent") are skipped.
/// </summary>
public static class BookUnlock
{
    public const string EffectName = "Action/Read_UnlockBook";

    public static BookRow? Read(int item, string? kind, string? recipes)
    {
        BookKind? bookKind = kind switch
        {
            "Production" => BookKind.Crafting,
            "Cooking" => BookKind.Cooking,
            "CookingShow" => BookKind.ShowsCooking,
            _ => null,
        };

        if (bookKind is not { } known) return null;

        var ids = new List<int>();

        foreach (var part in (recipes ?? "").Split(';'))
        {
            if (int.TryParse(part.Trim(), out var id) && id > 0) ids.Add(id);
        }

        return ids.Count == 0 ? null : new BookRow(item, known, ids.ToArray());
    }
}
