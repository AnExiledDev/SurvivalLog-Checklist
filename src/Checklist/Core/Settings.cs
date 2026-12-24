namespace Checklist.Core;

/// <summary>Which parts are on.</summary>
public readonly record struct Settings(bool ShowNames, bool ShowIcons, bool ShowHowTo)
{
    /// <summary>A fresh install shows everything the mod is for.</summary>
    public static readonly Settings Default = new(true, true, true);

    public bool IsAnyOn => ShowNames || ShowIcons || ShowHowTo;

    /// <summary>The names come with the guide, so showing names needs it built as much as the lines do.</summary>
    public bool NeedsGuide => ShowNames || ShowHowTo;
}
