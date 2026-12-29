using KotoPeek.UI;
using SkiaSharp;

namespace KotoPeek.DaveTheDiver.Themes;

/// <summary>Looks like the game's dialogue box: round corners, and two thin lines around a gradient.</summary>
internal sealed class DialogueSkin : GameSkin
{
    private const string DialogueImage = "UI_Dialog_TxtBox_Re";
    private const float WindowCorner = 14;
    private const float BoxCorner = 9;
    private const float OuterLineInset = 2.5f, OuterLineWidth = 1.5f;
    private const float InnerLineInset = 5.25f, InnerLineWidth = 1;
    private const byte InnerLineOpacity = 115;
    private const float BandInset = 2.5f; // so that a band doesn't cover the inner line
    private const byte BandOpacity = 150; // the gradient still shows under it

    /// <summary>The part of the image that is inside its lines.</summary>
    private static readonly SKRect ImageInside = new(10, 10, 1290, 230);

    /// <summary>The colors of the gradient in a few places, for when the game hasn't loaded the image.</summary>
    private static readonly SKBitmap SimilarGradient = CreateGradient(5, new[]
    {
        "#002f43", "#002736", "#00202c", "#00202c", "#00202c",
        "#00364e", "#002e40", "#002534", "#002534", "#002534",
        "#00405c", "#00364b", "#002d3d", "#002d3e", "#002c3d",
        "#004764", "#003c54", "#003345", "#003346", "#003246"
    });

    public DialogueSkin(IGameImages images, bool isDark) : base(images, "UI_btn_pink", isDark) { }

    public override void DrawWindow(SKCanvas canvas, Theme theme, SKSize size, float headHeight) =>
        Draw(canvas, theme, size, WindowCorner);

    public override void DrawBox(SKCanvas canvas, Theme theme, SKSize size, bool isLight) => Draw(canvas, theme, size, BoxCorner);

    public override void DrawBand(SKCanvas canvas, SKRect bounds, SKColor color) =>
        base.DrawBand(canvas, SKRect.Inflate(bounds, -BandInset, 0), color.WithAlpha(BandOpacity));

    private void Draw(SKCanvas canvas, Theme theme, SKSize size, float corner)
    {
        var bounds = new SKRect(0, 0, size.Width, size.Height);
        DrawGradient(canvas, bounds, corner);
        DrawLine(canvas, bounds, corner, OuterLineInset, OuterLineWidth, theme.Line);
        DrawLine(canvas, bounds, corner, InnerLineInset, InnerLineWidth, theme.Line.WithAlpha(InnerLineOpacity));
    }

    private void DrawGradient(SKCanvas canvas, SKRect bounds, float corner)
    {
        using var shape = new SKRoundRect(bounds, corner);
        using SKPaint paint = CreateWindowPaint();
        canvas.Save();
        canvas.ClipRoundRect(shape, antialias: true);
        if (Images.Find(DialogueImage) is { } image)
        {
            canvas.DrawBitmap(image, ImageInside, bounds, paint);
        }
        else
        {
            // From the middle of the first pixel to the middle of the last, so the colors reach the edges
            var inside = new SKRect(0.5f, 0.5f, SimilarGradient.Width - 0.5f, SimilarGradient.Height - 0.5f);
            canvas.DrawBitmap(SimilarGradient, inside, bounds, paint);
        }
        canvas.Restore();
    }

    private static void DrawLine(SKCanvas canvas, SKRect bounds, float corner, float inset, float width, SKColor color)
    {
        using var paint = new SKPaint { Color = color, IsAntialias = true, IsStroke = true, StrokeWidth = width };
        canvas.DrawRoundRect(SKRect.Inflate(bounds, -inset, -inset), corner - inset, corner - inset, paint);
    }

    private static SKBitmap CreateGradient(int columns, string[] colors)
    {
        var info = new SKImageInfo(columns, colors.Length / columns, SKColorType.Rgba8888, SKAlphaType.Opaque);
        return new SKBitmap(info) { Pixels = colors.Select(SKColor.Parse).ToArray() };
    }
}
