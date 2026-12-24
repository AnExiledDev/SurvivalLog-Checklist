using System;
using System.Globalization;

namespace Checklist.Core;

/// <summary>
/// A message from page.js, sent as "slmod|checklist|&lt;verb&gt;[|&lt;value&gt;]": the Codex has opened, it is showing a
/// tab the page has no lines for, or the script is missing.
/// </summary>
public abstract record PageCommand
{
    public const string Prefix = "slmod|checklist|";

    private PageCommand()
    {
    }

    /// <summary>
    /// The page wants the lines of one tab, 0 (Food) to 8 (Bartend), for the guide with this stamp. The tab is the Codex
    /// category minus 1, never the tab's place in the Codex's row, which shifts when the game hides an empty tab.
    /// </summary>
    public sealed record Need(int Tab, int Stamp) : PageCommand;

    /// <summary>The Codex has just come on screen.</summary>
    public sealed record Opened : PageCommand;

    public sealed record NoScript : PageCommand;

    public sealed record Unknown(string Text) : PageCommand;

    public static PageCommand Parse(string? message)
    {
        if (message == null || !message.StartsWith(Prefix, StringComparison.Ordinal)) return new Unknown(message ?? "");

        var body = message.Substring(Prefix.Length);

        if (body == "noscript") return new NoScript();
        if (body == "open") return new Opened();

        var parts = body.Split('|');

        if (parts.Length == 3 && parts[0] == "need" && TryNumber(parts[1], out var tab) && TryNumber(parts[2], out var stamp) && tab >= 0 && tab < Guide.TabCount)
        {
            return new Need(tab, stamp);
        }

        return new Unknown(body);
    }

    private static bool TryNumber(string text, out int number) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number);
}
