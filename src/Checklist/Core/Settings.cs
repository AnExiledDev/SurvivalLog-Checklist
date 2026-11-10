namespace Checklist.Core;

/// <summary>What the player turned on. Everything is off until they do.</summary>
public readonly record struct Settings(bool ShowNames, bool ShowIcons, bool ShowHowTo)
{
    public bool IsAnyOn => ShowNames || ShowIcons || ShowHowTo;

    /// <summary>The names come with the guide, so showing names needs it built as much as the lines do.</summary>
    public bool NeedsGuide => ShowNames || ShowHowTo;
}
