using Checklist.Core;
using ExiledToolkit.Kit;
using Xunit;

namespace Checklist.Tests;

/// <summary>Switches the translation every phrase reads, so it never runs beside the tests that expect English.</summary>
[CollectionDefinition(nameof(LanguageKeyTests), DisableParallelization = true)]
[Collection(nameof(LanguageKeyTests))]
public class LanguageKeyTests
{
    [Fact]
    public void Picking_another_language_for_the_mods_changes_the_key_while_the_game_stays_in_english()
    {
        var english = Words.LanguageKey("en", false);

        try
        {
            Translation.Use("fr-FR", new Dictionary<string, TranslatedText> { [Words.Title.En] = new("Comment l'obtenir") });

            Assert.NotEqual(english, Words.LanguageKey("en", false));
        }
        finally
        {
            Translation.Use("en", null);
        }

        Assert.Equal(english, Words.LanguageKey("en", false));
    }

    [Fact]
    public void Switching_the_games_language_changes_the_key()
    {
        Assert.NotEqual(Words.LanguageKey("en", false), Words.LanguageKey("ko-KR", false));
        Assert.NotEqual(Words.LanguageKey("en", false), Words.LanguageKey("zh", true));
    }
}
