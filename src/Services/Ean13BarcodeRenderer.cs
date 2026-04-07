using BarcodeGeneratorCli.Models;
using SkiaSharp;

namespace BarcodeGeneratorCli.Services;

public sealed class Ean13BarcodeRenderer : IBarcodeRenderer
{
    private static readonly string[] PreferredTypefaceFamilies =
    [
        "OCR-B",
        "OCR B",
        "OCRB",
        "OCR B Std",
        "OCRB Std",
        "Arial",
        "Segoe UI",
        "Helvetica",
        "Liberation Sans"
    ];

    private readonly Ean13SymbolLayoutFactory _layoutFactory;

    public Ean13BarcodeRenderer()
        : this(new Ean13SymbolLayoutFactory())
    {
    }

    public Ean13BarcodeRenderer(Ean13SymbolLayoutFactory layoutFactory)
    {
        _layoutFactory = layoutFactory;
    }

    public BarcodeKind Kind => BarcodeKind.Ean13;

    public string FileNamePrefix => "ean13";

    public SKBitmap Render(string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        var layout = _layoutFactory.Create(content);
        return CreateBarcodeBitmap(layout);
    }

    private static SKBitmap CreateBarcodeBitmap(Ean13SymbolLayout layout)
    {
        var bitmap = new SKBitmap(layout.TotalWidthPixels, layout.TotalHeightPixels);

        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);

        using var barPaint = new SKPaint
        {
            Color = SKColors.Black,
            IsAntialias = false,
            Style = SKPaintStyle.Fill
        };

        using var textPaint = new SKPaint
        {
            Color = SKColors.Black,
            IsAntialias = true
        };

        using var textTypeface = ResolveTextTypeface();
        using var textFont = new SKFont(textTypeface, layout.TextHeightModules * layout.ModuleWidthPixels * 0.72f);

        DrawBarcode(canvas, barPaint, textPaint, textFont, layout);
        return bitmap;
    }

    private static void DrawBarcode(SKCanvas canvas, SKPaint barPaint, SKPaint textPaint, SKFont textFont, Ean13SymbolLayout layout)
    {
        var moduleWidth = layout.ModuleWidthPixels;
        var barTop = layout.TopMarginModules * moduleWidth;
        var dataBarBottom = barTop + (layout.NormalBarHeightModules * moduleWidth);
        var guardBarBottom = dataBarBottom + (layout.GuardExtensionModules * moduleWidth);

        for (var bodyModuleIndex = 0; bodyModuleIndex < layout.BodyPattern.Length; bodyModuleIndex++)
        {
            if (layout.BodyPattern[bodyModuleIndex] == '1')
            {
                var x = (layout.QuietZoneLeftModules + bodyModuleIndex) * moduleWidth;
                var barBottom = layout.IsGuardBarModule(bodyModuleIndex) ? guardBarBottom : dataBarBottom;
                canvas.DrawRect(x, barTop, moduleWidth, barBottom - barTop, barPaint);
            }
        }

        DrawHumanReadableText(canvas, textPaint, textFont, layout, guardBarBottom);
    }

    private static void DrawHumanReadableText(SKCanvas canvas, SKPaint textPaint, SKFont textFont, Ean13SymbolLayout layout, int guardBarBottom)
    {
        var metrics = textFont.Metrics;
        var baseline = guardBarBottom + (layout.TextGapModules * layout.ModuleWidthPixels) - metrics.Ascent;

        DrawCenteredTextInZone(canvas, textPaint, textFont, layout.FirstDigit, baseline);
        DrawCenteredTextInZone(canvas, textPaint, textFont, layout.LeftDigits, baseline);
        DrawCenteredTextInZone(canvas, textPaint, textFont, layout.RightDigits, baseline);
    }

    private static void DrawCenteredTextInZone(SKCanvas canvas, SKPaint textPaint, SKFont textFont, Ean13TextPlacement placement, float baseline)
    {
        var zoneLeft = placement.StartModule * Ean13SymbolLayout.DefaultModuleWidthPixels;
        var zoneWidth = placement.WidthModules * Ean13SymbolLayout.DefaultModuleWidthPixels;
        var textWidth = MeasureTextWidth(textFont, textPaint, placement.Text);
        var textLeft = zoneLeft + ((zoneWidth - textWidth) / 2f);

        canvas.DrawText(placement.Text, textLeft, baseline, SKTextAlign.Left, textFont, textPaint);
    }

    private static float MeasureTextWidth(SKFont textFont, SKPaint textPaint, string text)
    {
        textFont.MeasureText(text, out var bounds, textPaint);
        return bounds.Width;
    }

    private static SKTypeface ResolveTextTypeface()
    {
        foreach (var familyName in PreferredTypefaceFamilies)
        {
            var typeface = SKTypeface.FromFamilyName(familyName);
            if (typeface is null)
            {
                continue;
            }

            if (familyName.StartsWith("OCR", StringComparison.OrdinalIgnoreCase))
            {
                if (typeface.FamilyName.Contains("OCR", StringComparison.OrdinalIgnoreCase))
                {
                    return typeface;
                }

                typeface.Dispose();
                continue;
            }

            return typeface;
        }

        return SKTypeface.Default;
    }
}
