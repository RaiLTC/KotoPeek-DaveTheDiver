using KotoPeek.UI;
using SkiaSharp;

namespace KotoPeek.DaveTheDiver.Themes;

/// <summary>Uses the window that the game shows after a dive in the jungle.</summary>
internal sealed class DiveResultSkin : GameSkin
{
    private const string WindowImage = "UI_Jungle_DiveResult_MainBox";
    private const float Corner = 12;
    private const float HeadLine = 6; // the head ends this far above the body, with a line between them

    // The parts of the image: corner, middle, corner, and corner, head, line, body, corner
    private static readonly float[] Columns = { 0, 12, 18, 30 };
    private static readonly float[] Rows = { 0, 12, 38, 44, 48, 60 };
    private static readonly float[] HeadRows = { 0, 12, 38 };
    private static readonly float[] BodyRows = { 44, 48, 60 };

    public DiveResultSkin(IGameImages images, bool isDark) : base(images, "UI_btn_Yellow", isDark) { }

    public override void DrawWindow(SKCanvas canvas, Theme theme, SKSize size, float headHeight)
    {
        if (headHeight == 0)
        {
            DrawBox(canvas, theme, size, isLight: false);
            return;
        }
        if (Images.Find(WindowImage) is not { } image)
        {
            DrawSimilar(canvas, theme, size, Corner, theme.Background);
            canvas.Save();
            canvas.ClipRect(new SKRect(FrameWidth, FrameWidth, size.Width - FrameWidth, headHeight));
            FillInside(canvas, size, Corner, theme.Head);
            canvas.Restore();
            return;
        }
        using SKPaint paint = CreateWindowPaint();
        float[] y = { 0, Corner, headHeight - HeadLine, headHeight, size.Height - Corner, size.Height };
        StretchedImage.Draw(canvas, image, Columns, ColumnsFor(size.Width), Rows, y, paint);
    }

    /// <summary>All head (light) or all body. One half is drawn, and then the same again upside down.</summary>
    public override void DrawBox(SKCanvas canvas, Theme theme, SKSize size, bool isLight)
    {
        if (Images.Find(WindowImage) is not { } image)
        {
            DrawSimilar(canvas, theme, size, Corner * 2 / 3, isLight ? theme.Rule : theme.Background);
            return;
        }
        using SKPaint paint = CreateWindowPaint();
        float middle = MathF.Round(size.Height / 2);
        DrawHalf(middle);
        canvas.Save();
        canvas.Translate(0, size.Height);
        canvas.Scale(1, -1);
        DrawHalf(size.Height - middle);
        canvas.Restore();

        void DrawHalf(float height)
        {
            float[] y = isLight
                ? new[] { 0, Corner, height }
                : new[] { size.Height - height, size.Height - Corner, size.Height };
            StretchedImage.Draw(canvas, image, Columns, ColumnsFor(size.Width), isLight ? HeadRows : BodyRows, y, paint);
        }
    }

    private static float[] ColumnsFor(float width) => new[] { 0, Corner, width - Corner, width };

    private static void DrawSimilar(SKCanvas canvas, Theme theme, SKSize size, float corner, SKColor inside)
    {
        FillWithCutCorners(canvas, new SKRect(0, 0, size.Width, size.Height), corner, theme.Outside);
        FillWithCutCorners(canvas, new SKRect(2, 2, size.Width - 2, size.Height - 2), corner - 1, theme.Line);
        FillInside(canvas, size, corner, inside);
    }

    private static void FillInside(SKCanvas canvas, SKSize size, float corner, SKColor color)
    {
        var inside = new SKRect(FrameWidth, FrameWidth, size.Width - FrameWidth, size.Height - FrameWidth);
        FillWithCutCorners(canvas, inside, corner - 2, color);
    }

    private static void FillWithCutCorners(SKCanvas canvas, SKRect box, float corner, SKColor color)
    {
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        using var shape = new SKPath();
        shape.AddPoly(new SKPoint[]
        {
            new(box.Left + corner, box.Top),
            new(box.Right - corner, box.Top),
            new(box.Right, box.Top + corner),
            new(box.Right, box.Bottom - corner),
            new(box.Right - corner, box.Bottom),
            new(box.Left + corner, box.Bottom),
            new(box.Left, box.Bottom - corner),
            new(box.Left, box.Top + corner)
        });
        canvas.DrawPath(shape, paint);
    }
}
