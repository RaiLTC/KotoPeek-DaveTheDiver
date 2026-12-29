using KotoPeek.UI;
using SkiaSharp;

namespace KotoPeek.DaveTheDiver.Themes;

/// <summary>The themes that look like the game. Their colors were taken from its images.</summary>
internal static class DaveThemes
{
    public const string BlueHoleName = "Blue Hole", JungleName = "Jungle";

    private const float DarkInk = 0.82f;

    /// <summary>Adds them to the themes that can be picked.</summary>
    public static void Register(IGameImages images)
    {
        UI.Themes.Add(CreateBlueHole(images));
        UI.Themes.Add(CreateJungle(images));
    }

    private static ThemeChoice CreateBlueHole(IGameImages images)
    {
        var light = new Theme
        {
            Skin = new DialogueSkin(images, isDark: false),
            Line = SKColor.Parse("#01aeef"),
            Outside = SKColor.Parse("#002434"),
            Head = SKColor.Parse("#15556d"),
            Background = SKColor.Parse("#003346"),
            Box = SKColor.Parse("#002030"),
            Text = SKColor.Parse("#f2fbff"),
            Muted = SKColor.Parse("#74c9ea"),
            Title = SKColor.Parse("#ffd92e"),
            Rule = SKColor.Parse("#0b5674"),
            Button = SKColor.Parse("#ff0060"),
            ButtonLow = SKColor.Parse("#d20552"),
            ButtonText = SKColors.White
        };
        var dark = new Theme
        {
            Skin = new DialogueSkin(images, isDark: true),
            InkLeft = DarkInk,
            Line = SKColor.Parse("#0b6796"),
            Outside = SKColor.Parse("#000d13"),
            Head = SKColor.Parse("#09242e"),
            Background = SKColor.Parse("#00151d"),
            Box = SKColor.Parse("#00090e"),
            Text = SKColor.Parse("#d9e8ee"),
            Muted = SKColor.Parse("#5ba3bf"),
            Title = SKColor.Parse("#ffd92e"),
            Rule = SKColor.Parse("#0c3444"),
            Button = SKColor.Parse("#c4004a"),
            ButtonLow = SKColor.Parse("#96003a"),
            ButtonText = SKColors.White
        };
        var wordColors = new[]
        {
            new WordColors("Classic", "#6cb6ff", "#7fe08f", "#ff7ba8"),
            new WordColors("Reef", "#35dcff", "#c3a0ff", "#ff8468"),
            new WordColors("Deep sea", "#a9b4ff", "#4fe6b4", "#ffa63d")
        };
        return new ThemeChoice(BlueHoleName, light, dark, wordColors, DefaultWordColors: 2);
    }

    private static ThemeChoice CreateJungle(IGameImages images)
    {
        var light = new Theme
        {
            Skin = new DiveResultSkin(images, isDark: false),
            ButtonRadius = 6,
            Line = SKColor.Parse("#3a8b72"),
            Outside = SKColor.Parse("#0d211b"),
            Head = SKColor.Parse("#2a7767"),
            Background = SKColor.Parse("#132d25"),
            Box = SKColor.Parse("#0b1f19"),
            Text = SKColors.White,
            Muted = SKColor.Parse("#8fdcc4"),
            Title = SKColor.Parse("#ffe14a"),
            Rule = SKColor.Parse("#2a6654"),
            Button = SKColor.Parse("#f6ca00"),
            ButtonLow = SKColor.Parse("#c27c00"),
            ButtonText = SKColor.Parse("#123f33")
        };
        var dark = new Theme
        {
            Skin = new DiveResultSkin(images, isDark: true),
            ButtonRadius = 6,
            InkLeft = DarkInk,
            Line = SKColor.Parse("#255a4a"),
            Outside = SKColor.Parse("#050e0b"),
            Head = SKColor.Parse("#12322b"),
            Background = SKColor.Parse("#08130f"),
            Box = SKColor.Parse("#030a08"),
            Text = SKColor.Parse("#e3efe9"),
            Muted = SKColor.Parse("#6fb09b"),
            Title = SKColor.Parse("#ffe14a"),
            Rule = SKColor.Parse("#173a30"),
            Button = SKColor.Parse("#c39f00"),
            ButtonLow = SKColor.Parse("#855400"),
            ButtonText = SKColor.Parse("#123f33")
        };
        var wordColors = new[]
        {
            new WordColors("Classic", "#8cc8ff", "#8ff09c", "#ffa3c3"),
            new WordColors("Fruit", "#74e6ff", "#d2adff", "#ffb08e"),
            new WordColors("Flowers", "#d3caff", "#bdf56b", "#ffaedd")
        };
        return new ThemeChoice(JungleName, light, dark, wordColors);
    }
}
