using System.Text.Json;

namespace KotoPeek.DaveTheDiver;

/// <summary>The characters of the game, and whether they have a male or a female voice.</summary>
internal sealed class Characters
{
    private const string FileName = "character-voices.json"; // inside the dll

    // The same character, drawn in another way
    private static readonly string[] Prefixes = { "JDLC_" };
    private static readonly string[] Suffixes = { "Small", "_Small" };

    private Characters(IReadOnlyDictionary<string, bool> haveMaleVoice) => HaveMaleVoice = haveMaleVoice;

    public IReadOnlyDictionary<string, bool> HaveMaleVoice { get; }

    public static Characters Load()
    {
        using Stream file = typeof(Characters).Assembly.GetManifestResourceStream(FileName)
            ?? throw new InvalidOperationException($"{FileName} is missing");
        using JsonDocument content = JsonDocument.Parse(file);
        var isMale = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (JsonProperty character in content.RootElement.GetProperty("characters").EnumerateObject())
            isMale[character.Name] = character.Value.GetProperty("voice").GetString() == "male";
        return new Characters(isMale);
    }

    /// <summary>One name for all drawings of a character.</summary>
    public string NameOf(string drawing)
    {
        if (HaveMaleVoice.ContainsKey(drawing)) return drawing;
        string name = drawing;
        foreach (string prefix in Prefixes)
            if (name.StartsWith(prefix, StringComparison.Ordinal)) name = name[prefix.Length..];
        foreach (string suffix in Suffixes)
            if (name.EndsWith(suffix, StringComparison.Ordinal)) name = name[..^suffix.Length];
        return name;
    }
}
