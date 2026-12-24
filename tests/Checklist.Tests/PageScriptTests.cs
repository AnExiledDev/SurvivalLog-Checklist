using System.Reflection;
using Jint;
using Xunit;

namespace Checklist.Tests;

/// <summary>
/// page.js exactly as the plugin embeds it, run in Jint on a fake root page with the game's Codex in a frame, with
/// Exiled's Toolkit's page API (api.js) loaded first unless a test loads it after.
/// </summary>
public class PageScriptTests
{
    private const string AllOn = "window.__slchecklist.setup({names:true,icons:true,howto:true,stamp:1,title:'How to get it'});";

    private const string Opened = "slmod|checklist|open";

    private Engine _engine = Start(isToolkitFirst: true);

    /// <summary>The game can run either script first, and the web view can reload and run them again in the other order.</summary>
    private static Engine Start(bool isToolkitFirst)
    {
        var engine = new Engine();

        engine.Execute(Resource("Checklist.Tests.CodexFake.js"));

        if (isToolkitFirst) engine.Execute(Resource("ExiledToolkit.api.js"));

        engine.Execute(Resource("Checklist.page.js"));

        return engine;
    }

    private static string Resource(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name) ?? throw new InvalidOperationException("missing resource " + name);
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }

    private void Run(string statements) => _engine.Execute(statements);

    private string Text(string expression) => _engine.Evaluate(expression).AsString();

    private bool Is(string expression) => _engine.Evaluate(expression).AsBoolean();

    private int Number(string expression) => (int)_engine.Evaluate(expression).AsNumber();

    /// <summary>What the page asked the plugin for, without its word that the Codex opened.</summary>
    private string[] Posted() => Sent().Where(m => m != Opened).ToArray();

    private string[] Sent() => _engine.Evaluate("ours().join('\\n')").AsString().Split('\n', StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void With_every_setting_off_the_codex_is_left_as_the_game_draws_it()
    {
        Run("var codex = openCodex(foods()); codex.select(2101); var searches = countSearches(codex.doc); tick(); tick(); var searched = searches.count;");

        Assert.Equal(0, Number("searched"));
        Assert.Equal("???|Crackers|???", Text("codex.names()"));
        Assert.Equal("???", Text("codex.detailName()"));
        Assert.False(Is("codex.root.classList.contains('slck-icons')"));
        Assert.Equal(0, Number("codex.doc.querySelectorAll('#slck-style').length"));
        Assert.Empty(Posted());
    }

    [Fact]
    public void Names_on_shows_the_name_of_every_locked_entry_and_leaves_unlocked_ones_alone()
    {
        Run("var codex = openCodex(foods()); codex.select(2103); window.__slchecklist.setup({names:true, stamp:1}); tick();");

        Assert.Equal("???|Crackers|???", Text("codex.names()"));
        Assert.Equal(new[] { "slmod|checklist|need|0|1" }, Posted());

        Run("window.__slchecklist.lines(0, 1, {}, foodNames()); settle();");

        Assert.Equal("Hardtack|Crackers|Rice", Text("codex.names()"));
        Assert.Equal("Rice", Text("codex.detailName()"));
        Assert.True(Is("codex.root.classList.contains('slck-names')"));
        Assert.False(Is("codex.root.classList.contains('slck-icons')"));
        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
    }

    /// <summary>The Codex leaves out a tab with nothing in it, so the first tab shown can be Dish.</summary>
    [Fact]
    public void With_an_empty_tab_hidden_the_page_asks_for_the_tab_it_shows()
    {
        Run("var codex = openCodex([entry(7001, '', false)], [2, 3, 4, 5, 6, 7, 9]); window.__slchecklist.setup({names:true, stamp:1}); tick();");

        Assert.Equal(new[] { "slmod|checklist|need|1|1" }, Posted());

        Run("window.__slchecklist.lines(1, 1, {}, {'7001': 'Stew'}); settle();");

        Assert.Equal("Stew", Text("codex.names()"));
    }

    /// <summary>
    /// The guide has nothing for Feed, which holds no entries in this game version, or for a mod's tab. On those the
    /// page asks for nothing and leaves the names as the game draws them.
    /// </summary>
    [Theory]
    [InlineData("7", "[1, 2, 3, 4, 5, 6, 7, 8, 9]")]
    [InlineData("'mod'", "[1, 2, 3, 4, 5, 6, 7, 8, 9, 'mod']")]
    [InlineData("'mod'", "[1, 2, 3, 4, 5, 6, 7, 'mod']")]
    public void A_tab_the_guide_has_nothing_for_asks_for_nothing_and_keeps_the_question_marks(string tab, string shown)
    {
        Run(AllOn + "var codex = openCodex(foods(), " + shown + "); window.__slchecklist.lines(0, 1, {'2101': ['Buy it']}, foodNames());");
        Run("codex.load(" + tab + ", foods()); codex.select(2101); tick(); settle();");

        Assert.Empty(Posted());
        Assert.Equal("???|Crackers|???", Text("codex.names()"));
        Assert.Equal("???", Text("codex.detailName()"));
        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
    }

    /// <summary>
    /// Bartending is category 9, guide tab 8. With Feed hidden it sits eighth in the row, where Feed would be, and the
    /// page still asks for the drink lines.
    /// </summary>
    [Fact]
    public void The_mix_drinks_tab_gets_its_names_and_lines_with_feed_hidden()
    {
        Run(AllOn + "var codex = openCodex(foods(), [1, 2, 3, 4, 5, 6, 7, 9]); window.__slchecklist.lines(0, 1, {}, foodNames());");
        Run("codex.load(8, [entry(1, '', false), entry(2, 'Whiskey Cola', true)]); codex.select(1); settle();");

        Assert.Equal(new[] { "slmod|checklist|need|8|1" }, Posted());

        Run("window.__slchecklist.lines(8, 1, {'1': ['Mix at a Bar Counter: Whisky, Soda Water x2', 'Serve it: Add Ice']}, {'1': 'Whiskey Highball'}); settle();");

        Assert.Equal("Whiskey Highball|Whiskey Cola", Text("codex.names()"));
        Assert.Equal("Whiskey Highball", Text("codex.detailName()"));
        Assert.Equal("Mix at a Bar Counter: Whisky, Soda Water x2|Serve it: Add Ice", Text("codex.blockLines()"));
        Assert.StartsWith("Mix drinks to obtain this entry", Text("codex.detail.querySelector('.detail-locked-hint').textContent"));
    }

    [Fact]
    public void A_name_is_written_as_text_never_as_markup()
    {
        Run("var codex = openCodex([entry(1, '', false)]); window.__slchecklist.setup({names:true, stamp:1}); tick();");
        Run("window.__slchecklist.lines(0, 1, {}, {'1': '<b>Bold</b>'}); settle();");

        Assert.Equal("<b>Bold</b>", Text("codex.names()"));
        Assert.Equal(0, Number("codex.grid.querySelectorAll('b').length"));
    }

    [Fact]
    public void Turning_names_off_again_brings_the_question_marks_back()
    {
        Run("var codex = openCodex(foods()); codex.select(2101); window.__slchecklist.setup({names:true, icons:true, stamp:1}); tick();");
        Run("window.__slchecklist.lines(0, 1, {}, foodNames()); settle();");

        Assert.Equal("Hardtack", Text("codex.detailName()"));

        Run("window.__slchecklist.setup({names:false, icons:false}); tick();");

        Assert.Equal("???|Crackers|???", Text("codex.names()"));
        Assert.Equal("???", Text("codex.detailName()"));
        Assert.False(Is("codex.root.classList.contains('slck-names')"));
        Assert.False(Is("codex.root.classList.contains('slck-icons')"));
    }

    [Fact]
    public void Icons_on_marks_the_codex_so_locked_icons_are_dimmed_instead_of_blacked_out()
    {
        Run("var codex = openCodex(foods()); window.__slchecklist.setup({icons:true}); tick();");

        Assert.True(Is("codex.root.classList.contains('slck-icons')"));
        Assert.Equal("???|Crackers|???", Text("codex.names()"));
        Assert.Contains(".slck-icons .entry.locked .entry-icon img", Text("codex.doc.querySelector('#slck-style').textContent"));
    }

    [Fact]
    public void A_filtered_list_keeps_each_name_on_its_own_entry()
    {
        Run("var codex = openCodex(foods()); window.__slchecklist.setup({names:true, stamp:1}); tick(); window.__slchecklist.lines(0, 1, {}, foodNames()); settle();");
        Run("codex.filter(function (e) { return !e.isUnlocked; }); settle();");

        Assert.Equal("Hardtack|Rice", Text("codex.names()"));

        Run("codex.filter(function (e) { return e.sourceId !== 2101; }); settle();");

        Assert.Equal("Crackers|Rice", Text("codex.names()"));
    }

    [Fact]
    public void An_entry_unlocked_while_the_codex_is_open_gets_the_name_the_game_writes()
    {
        Run("var codex = openCodex(foods()); window.__slchecklist.setup({names:false, icons:true}); tick();");
        Run("codex.load(0, [entry(2101, 'Hardtack', true), entry(2102, 'Crackers', true), entry(2103, 'Rice', false)]); settle(); tick();");

        Assert.Equal("Hardtack|Crackers|???", Text("codex.names()"));
    }

    [Fact]
    public void The_page_redraws_in_the_frame_after_the_game_does_without_waiting_for_a_check()
    {
        Run("var codex = openCodex(foods()); window.__slchecklist.setup({names:true, stamp:1}); tick();");
        Run("window.__slchecklist.lines(1, 1, {}, {'7001': 'Stew', '7002': 'Soup'}); settle();");
        Run("codex.load(1, [entry(7001, 'Stew', false), entry(7002, 'Soup', false)]); flush();");

        Assert.Equal("???|???", Text("codex.names()"));

        Run("nextFrame();");

        Assert.Equal("Stew|Soup", Text("codex.names()"));
    }

    [Fact]
    public void Many_game_changes_in_one_frame_make_one_pass()
    {
        Run("var codex = openCodex(foods()); window.__slchecklist.setup({names:true}); tick(); settle();");
        Run("codex.select(2101); flush(); codex.select(2103); flush(); codex.filter(function () { return true; }); flush();");

        Assert.Equal(1, Number("frameCallbacks.length"));
    }

    [Fact]
    public void Once_drawn_an_open_codex_is_not_searched_again()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); window.__slchecklist.lines(0, 1, {'2101': ['Buy it']}); settle();");
        Run("var searches = countSearches(codex.doc); tick(); tick(); settle(); tick();");

        Assert.Equal(0, Number("searches.count"));
    }

    [Fact]
    public void A_closed_codex_is_not_touched()
    {
        Run("var codex = openCodex(foods()); codex.frame.style.display = 'none'; " + AllOn + " tick();");

        Assert.Equal("???|Crackers|???", Text("codex.names()"));
        Assert.Empty(Sent());
        Assert.Equal(0, Number("codex.doc.querySelectorAll('#slck-style').length"));

        Run("codex.select(2101); settle(); tick();");

        Assert.Empty(Sent());
    }

    [Fact]
    public void The_plugin_is_told_each_time_the_codex_opens_and_the_page_is_drawn_then()
    {
        Run("var codex = openCodex(foods()); codex.frame.style.display = 'none'; codex.select(2101); " + AllOn + " tick(); show(codex.frame, true);");

        Assert.Equal(new[] { Opened, "slmod|checklist|need|0|1" }, Sent());
        Assert.True(Is("codex.root.classList.contains('slck-icons')"));

        Run("show(codex.frame, true); tick(); settle();");

        Assert.Single(Sent(), Opened);

        Run("show(codex.frame, false); show(codex.frame, true);");

        Assert.Equal(2, Sent().Count(m => m == Opened));
    }

    [Fact]
    public void With_every_setting_off_again_opening_the_codex_does_nothing()
    {
        Run(AllOn + "var codex = openCodex(foods()); tick(); window.__slchecklist.setup({names:false, icons:false, howto:false}); posted = [];");
        Run("show(codex.frame, false); show(codex.frame, true); codex.select(2101); settle();");

        Assert.Empty(Sent());
        Assert.False(Is("codex.root.classList.contains('slck-icons')"));
    }

    /// <summary>The page can be found before the game has drawn anything in it.</summary>
    [Fact]
    public void A_codex_the_game_draws_after_it_is_found_is_still_marked()
    {
        Run("var codex = openCodex(foods()); var app = codex.root.parentNode; codex.root.remove(); " + AllOn + " tick();");

        Assert.False(Is("codex.root.classList.contains('slck-icons')"));

        Run("app.appendChild(codex.root); settle();");

        Assert.True(Is("codex.root.classList.contains('slck-icons')"));
    }

    [Fact]
    public void How_to_get_asks_the_plugin_for_the_open_tab_once()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); tick(); codex.select(2103); settle(); tick();");

        Assert.Equal(new[] { "slmod|checklist|need|0|1" }, Posted());
        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
    }

    [Fact]
    public void Nothing_is_asked_for_before_the_plugin_has_a_guide_or_while_no_locked_entry_is_selected()
    {
        Run("window.__slchecklist.setup({howto:true, stamp:0}); var codex = openCodex(foods()); codex.select(2101); tick();");

        Assert.Empty(Posted());

        Run("codex.select(2102); settle(); window.__slchecklist.setup({stamp:1}); tick();");

        Assert.Empty(Posted());
    }

    [Fact]
    public void The_lines_go_under_the_hint_of_a_locked_entry_with_their_title()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick();");
        Run("window.__slchecklist.lines(0, 1, {'2101': ['Buy before the disaster: Discount Mart', 'Trade with a stranger'], '2103': ['Harvest: Rice']});");

        Assert.Equal("Buy before the disaster: Discount Mart|Trade with a stranger", Text("codex.blockLines()"));
        Assert.Equal("How to get it", Text("codex.detail.querySelector('.slck-howto-title').textContent"));
        Assert.True(Is("codex.block().parentNode === codex.detail.querySelector('.detail-locked-hint')"));
        Assert.True(Is("codex.detail.classList.contains('slck-top')"));
        Assert.StartsWith("Eat food to obtain this entry", Text("codex.detail.querySelector('.detail-locked-hint').textContent"));

        Run("codex.select(2103); settle();");

        Assert.Equal("Harvest: Rice", Text("codex.blockLines()"));
        Assert.Equal(1, Number("codex.detail.querySelectorAll('.slck-howto').length"));
    }

    // Field Guide's page API as its page.js exposes it: codexPage(tab, sourceId) gives the page for an entry or null,
    // show(kind, id) opens it. This one knows every entry but 2103 and records what it was asked to open.
    private const string FieldGuide =
        "var shown = []; window.__slfieldguide = { codexPage: function (tab, id) { return id === 2103 ? null : { kind: 'item', id: id }; }," +
        " show: function (kind, id) { shown.push(kind + '=' + id); } };";

    private const string FoodLines = "window.__slchecklist.lines(0, 1, {'2101': ['Buy before the disaster: Discount Mart'], '2103': ['Harvest: Rice']});";

    private string? LinkText() => _engine.Evaluate("(function (l) { return l ? l.textContent : null; })(codex.detail.querySelector('.slck-howto-link'))").ToObject() as string;

    [Fact]
    public void With_field_guide_installed_the_list_ends_with_a_link_that_opens_the_entry_there()
    {
        Run(FieldGuide + AllOn + "var codex = openCodex(foods()); codex.select(2101); tick();" + FoodLines);

        Assert.Equal("Open in Field Guide", LinkText());

        Run("codex.detail.querySelector('.slck-howto-link').listeners.click[0]({ stopPropagation: function () {} });");

        Assert.Equal("item=2101", Text("shown.join(',')"));
    }

    [Fact]
    public void Without_field_guide_or_for_an_entry_it_has_no_page_for_there_is_no_link()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick();" + FoodLines);

        Assert.Equal("Buy before the disaster: Discount Mart", Text("codex.blockLines()"));
        Assert.Null(LinkText());

        Run(FieldGuide + "codex.select(2103); settle();");

        Assert.Equal("Harvest: Rice", Text("codex.blockLines()"));
        Assert.Null(LinkText());
    }

    [Fact]
    public void Field_guide_loading_after_the_list_is_drawn_adds_the_link_the_next_time_the_codex_opens()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick();" + FoodLines);

        Assert.Null(LinkText());

        Run(FieldGuide + "show(codex.frame, false); show(codex.frame, true);");

        Assert.Equal("Open in Field Guide", LinkText());
        Assert.Equal(1, Number("codex.detail.querySelectorAll('.slck-howto-link').length"));
    }

    [Fact]
    public void An_unlocked_entry_gets_no_list_and_the_panel_goes_back_to_the_game_layout()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); window.__slchecklist.lines(0, 1, {'2101': ['Buy it']});");
        Run("codex.select(2102); settle();");

        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
        Assert.False(Is("codex.detail.classList.contains('slck-top')"));
        Assert.Equal("Crackers", Text("codex.detailName()"));
    }

    [Fact]
    public void A_list_the_game_redraws_away_comes_back()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); window.__slchecklist.lines(0, 1, {'2101': ['Buy it']});");
        Run("codex.detail.querySelector('.detail-locked-hint').textContent = 'Eat food to obtain this entry'; settle();");

        Assert.Equal("Buy it", Text("codex.blockLines()"));
    }

    [Fact]
    public void Each_tab_keeps_its_own_lines_and_is_asked_for_once()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); window.__slchecklist.lines(0, 1, {'2101': ['Food line']});");
        Run("codex.load(1, [entry(2101, 'Stew', false)]); codex.select(2101); settle();");

        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
        Assert.Equal(new[] { "slmod|checklist|need|0|1", "slmod|checklist|need|1|1" }, Posted());

        Run("window.__slchecklist.lines(1, 1, {'2101': ['Dish line']});");

        Assert.Equal("Dish line", Text("codex.blockLines()"));
        Assert.StartsWith("Cook food to obtain this entry", Text("codex.detail.querySelector('.detail-locked-hint').textContent"));

        Run("codex.load(0, foods()); codex.select(2101); settle();");

        Assert.Equal("Food line", Text("codex.blockLines()"));
        Assert.Equal(2, Posted().Length);
    }

    [Fact]
    public void Lines_from_an_older_guide_are_dropped_and_a_new_guide_is_asked_for_again()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); window.__slchecklist.lines(0, 1, {'2101': ['English line']});");
        Run("window.__slchecklist.setup({stamp:2, title:'Title two'});");

        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
        Assert.Equal(new[] { "slmod|checklist|need|0|1", "slmod|checklist|need|0|2" }, Posted());

        Run("window.__slchecklist.lines(0, 1, {'2101': ['Late English line']});");

        Assert.Null(_engine.Evaluate("codex.block()").ToObject());

        Run("window.__slchecklist.lines(0, 2, {'2101': ['New line']});");

        Assert.Equal("New line", Text("codex.blockLines()"));
        Assert.Equal("Title two", Text("codex.detail.querySelector('.slck-howto-title').textContent"));
    }

    [Fact]
    public void Turning_how_to_get_off_takes_the_list_out()
    {
        Run(AllOn + "var codex = openCodex(foods()); codex.select(2101); tick(); window.__slchecklist.lines(0, 1, {'2101': ['Buy it']}, foodNames());");
        Run("window.__slchecklist.setup({howto:false});");

        Assert.Null(_engine.Evaluate("codex.block()").ToObject());
        Assert.False(Is("codex.detail.classList.contains('slck-top')"));
        Assert.Equal("Hardtack", Text("codex.detailName()"));
    }

    [Fact]
    public void The_page_script_works_when_the_toolkit_loads_after_it()
    {
        _engine = Start(isToolkitFirst: false);
        Run("var codex = openCodex(foods()); window.__slchecklist.setup({names:true, stamp:1}); tick();");

        Assert.Equal("???|Crackers|???", Text("codex.names()"));

        _engine.Execute(Resource("ExiledToolkit.api.js"));
        Run("tick(); window.__slchecklist.lines(0, 1, {}, foodNames()); settle();");

        Assert.Equal("Hardtack|Crackers|Rice", Text("codex.names()"));
    }

    [Fact]
    public void Running_the_script_twice_keeps_the_first_copy()
    {
        Run("var first = window.__slchecklist;");
        _engine.Execute(Resource("Checklist.page.js"));

        Assert.True(Is("first === window.__slchecklist"));
    }
}
