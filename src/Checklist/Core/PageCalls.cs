using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ExiledToolkit.Web;

namespace Checklist.Core;

/// <summary>The calls the plugin makes on page.js, written as the script text that is run in the page.</summary>
public static class PageCalls
{
    /// <summary>
    /// What is on, the words the page shows, and the stamp of the guide the lines come from. A new stamp makes the
    /// page drop the lines it holds and ask again, so it never shows lines in the wrong language.
    /// </summary>
    public static string Setup(Settings settings, bool isChinese, int stamp) =>
        "setup({names:" + Flag(settings.ShowNames) + ",icons:" + Flag(settings.ShowIcons) + ",howto:" + Flag(settings.ShowHowTo) +
        ",stamp:" + stamp.ToString(CultureInfo.InvariantCulture) +
        ",title:" + JsText.Literal(Words.Title.Pick(isChinese)) +
        ",link:" + JsText.Literal(Words.FieldGuideLink.Pick(isChinese)) + "})";

    /// <summary>One tab's lines and names: lines(tab, stamp, {"id":["line", ...], ...}, {"id":"name", ...}).</summary>
    public static string Lines(int tab, int stamp, IReadOnlyDictionary<int, IReadOnlyList<string>> entries, IReadOnlyDictionary<int, string> names)
    {
        var text = new StringBuilder(64 + entries.Count * 160);

        text.Append("lines(").Append(tab.ToString(CultureInfo.InvariantCulture)).Append(',').Append(stamp.ToString(CultureInfo.InvariantCulture)).Append(",{");

        var isFirst = true;

        foreach (var entry in entries)
        {
            if (!isFirst) text.Append(',');

            isFirst = false;
            text.Append('"').Append(entry.Key.ToString(CultureInfo.InvariantCulture)).Append("\":[");

            for (var i = 0; i < entry.Value.Count; i++)
            {
                if (i > 0) text.Append(',');

                text.Append(JsText.Literal(entry.Value[i]));
            }

            text.Append(']');
        }

        text.Append("},{");
        isFirst = true;

        foreach (var name in names)
        {
            if (!isFirst) text.Append(',');

            isFirst = false;
            text.Append('"').Append(name.Key.ToString(CultureInfo.InvariantCulture)).Append("\":").Append(JsText.Literal(name.Value));
        }

        return text.Append("})").ToString();
    }

    private static string Flag(bool value) => value ? "true" : "false";
}
