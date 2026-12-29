using System.Text.RegularExpressions;
using TMPro;

namespace KotoPeek.DaveTheDiver.Patches;

/// <summary>Hides the game's furigana, and can bring them back.</summary>
internal static class FuriganaPatches
{
    private const string Feature = "Hiding furigana";
    private const int MostRemembered = 5000;

    /// <summary>How the game's texts are written: &lt;r=かんじ&gt;漢字&lt;/r&gt;</summary>
    private static readonly Regex Tags = new(
        "<r(?:uby)?=\"?[^\">]*\"?>(.*?)</r(?:uby)?>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase);

    // What the game makes of those tags: the kanji, then small raised kana that are moved back over them.
    // The small raised space at the start of a line stays, so the lines don't move.
    // It is inside the tags when the line starts with such a word.
    private const string Space = "<space=[^>]*>";
    private const string RaisedSpace = @"<voffset=[^>]*><size=[^>]*>\s</size></voffset>" + Space;
    private const string RaisedKana = "<voffset=[^>]*><size=[^>]*>[^<]*</size></voffset>";
    private static readonly Regex Made = new(
        $"<nobr>(?:{Space})?((?:{RaisedSpace})?[^<]*){Space}{RaisedKana}(?:{Space})?</nobr>");

    /// <summary>Lines without furigana, and what the game had made of them, to bring the furigana back.</summary>
    private static readonly Dictionary<string, string> Originals = new();

    public static bool AreHidden { get; set; }

    public static void Apply(GamePatcher patcher)
    {
        patcher.After(Feature, "RubyTextConverter", "ReplaceTags", typeof(FuriganaPatches), nameof(AfterMaking));
        patcher.Before(Feature, "TMPro.RubyTextMeshProUGUI", "ReplaceRubyTags", typeof(FuriganaPatches), nameof(BeforeMaking));
    }

    /// <summary>Hides the furigana of a text that is already on screen, or brings them back.</summary>
    public static void Update(TMP_Text text)
    {
        string wanted = AreHidden ? Remove(text.text) : Restore(text.text);
        if (wanted != text.text) text.text = wanted;
    }

    // The game makes them first, also when they are hidden. That way they can come back later.
    private static void AfterMaking(ref string __result)
    {
        if (AreHidden && __result != null) __result = Remove(__result);
    }

    private static void BeforeMaking(ref string __0)
    {
        if (AreHidden && __0 != null && __0.Contains("<r")) __0 = Tags.Replace(__0, "$1");
    }

    private static string Remove(string text)
    {
        if (!text.Contains("<voffset")) return text;
        string[] lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string plain = Made.Replace(lines[i], "$1");
            if (plain == lines[i]) continue;
            if (Originals.Count >= MostRemembered) Originals.Clear();
            Originals[plain] = lines[i];
            lines[i] = plain;
        }
        return string.Join("\n", lines);
    }

    private static string Restore(string text)
    {
        if (Originals.Count == 0) return text;
        return string.Join("\n", text.Split('\n').Select(line => Originals.GetValueOrDefault(line, line)));
    }
}
