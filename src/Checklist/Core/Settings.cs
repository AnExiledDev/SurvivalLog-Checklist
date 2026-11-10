namespace Checklist.Core;

/// <summary>What the player turned on. Everything is off until they do.</summary>
public readonly record struct Settings(bool ShowNames, bool ShowIcons, bool ShowHowTo)
{
    public bool IsAnyOn => ShowNames || ShowIcons || ShowHowTo;
}
