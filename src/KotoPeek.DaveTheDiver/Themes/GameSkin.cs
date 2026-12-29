using KotoPeek.UI;
using SkiaSharp;

namespace KotoPeek.DaveTheDiver.Themes;

/// <summary>What the skins with the game's own images have in common: the buttons.</summary>
internal abstract class GameSkin : Skin
{
    private const string PlainButtonImage = "UI_btn_white";
    private const float ButtonGlow = 2; // around the button, inside its image
    private const float HoverBrightness = 1.12f;

    /// <summary>More than enough to make the game's windows solid, which are a little see-through.</summary>
    protected const float Solid = 1.1f;

    private static readonly float[] ButtonColumns = { 0, 8, 12, 20 };
    private static readonly float[] ButtonRows = { 0, 8, 34, 44 };

    private readonly string _accentButtonImage;
    private readonly float _buttonBrightness;

    /// <param name="accentButtonImage">The name of the game's image for a pressed button.</param>
    /// <param name="isDark">Whether everything is darker than in the game.</param>
    protected GameSkin(IGameImages images, string accentButtonImage, bool isDark)
    {
        Images = images;
        _accentButtonImage = accentButtonImage;
        Brightness = isDark ? 0.42f : 1;
        _buttonBrightness = isDark ? 0.77f : 1;
    }

    protected IGameImages Images { get; }

    /// <summary>How much of the window's brightness is left.</summary>
    protected float Brightness { get; }

    protected SKPaint CreateWindowPaint() => StretchedImage.CreatePaint(Brightness, Brightness, Brightness, Solid);

    public override bool DrawPressedButton(SKCanvas canvas, SKRect bounds, ButtonLook look, bool isHovered)
    {
        if (Images.Find(look.IsAccent ? _accentButtonImage : PlainButtonImage) is not { } image) return false;

        float brightness = isHovered ? HoverBrightness : 1;
        using SKPaint paint = look.IsAccent
            ? CreateButtonPaint(SKColors.White, brightness * _buttonBrightness)
            : CreateButtonPaint(look.Fill ?? SKColors.White, brightness);
        SKRect b = SKRect.Inflate(bounds, ButtonGlow, ButtonGlow);
        float[] x = { b.Left, b.Left + 8, b.Right - 8, b.Right };
        float[] y = { b.Top, b.Top + 8, b.Bottom - 10, b.Bottom };
        StretchedImage.Draw(canvas, image, ButtonColumns, x, ButtonRows, y, paint);
        return true;
    }

    private static SKPaint CreateButtonPaint(SKColor color, float brightness) =>
        StretchedImage.CreatePaint(color.Red / 255f * brightness, color.Green / 255f * brightness, color.Blue / 255f * brightness);
}
