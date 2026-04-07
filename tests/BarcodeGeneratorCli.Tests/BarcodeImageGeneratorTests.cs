using BarcodeGeneratorCli.Models;
using BarcodeGeneratorCli.Services;
using SkiaSharp;
using Xunit;

namespace BarcodeGeneratorCli.Tests;

public sealed class BarcodeImageGeneratorTests
{
    private readonly Ean13SymbolLayoutFactory _layoutFactory = new();
    private readonly BarcodeImageGenerator _generator = new();

    [Fact]
    public void Generate_WithValidCode_KeepsConfiguredQuietZonesClear()
    {
        const string code = "5901234123457";
        var layout = _layoutFactory.Create(code);
        using var bitmap = RenderBarcode(code);
        var barAreaBottom = (layout.TopMarginModules + layout.NormalBarHeightModules + layout.GuardExtensionModules) * layout.ModuleWidthPixels;

        for (var x = 0; x < layout.QuietZoneLeftModules * layout.ModuleWidthPixels; x++)
        {
            for (var y = 0; y < barAreaBottom; y++)
            {
                Assert.True(IsWhite(bitmap.GetPixel(x, y)), $"Expected left quiet zone to remain white at ({x}, {y}).");
            }
        }

        var rightQuietZoneStart = bitmap.Width - (layout.QuietZoneRightModules * layout.ModuleWidthPixels);

        for (var x = rightQuietZoneStart; x < bitmap.Width; x++)
        {
            for (var y = 0; y < bitmap.Height; y++)
            {
                Assert.True(IsWhite(bitmap.GetPixel(x, y)), $"Expected right quiet zone to remain white at ({x}, {y}).");
            }
        }
    }

    [Fact]
    public void Generate_WithValidCode_ExtendsGuardBarsBelowDataBars()
    {
        const string code = "5901234123457";
        var layout = _layoutFactory.Create(code);
        using var bitmap = RenderBarcode(code);

        var firstLeftDataBarX = (layout.QuietZoneLeftModules + 3) * layout.ModuleWidthPixels;
        var startGuardBarX = layout.QuietZoneLeftModules * layout.ModuleWidthPixels;

        var dataBarBottom = FindBottomBlackPixel(bitmap, firstLeftDataBarX, bitmap.Height);
        var guardBarBottom = FindBottomBlackPixel(bitmap, startGuardBarX, bitmap.Height);

        Assert.True(guardBarBottom > dataBarBottom, $"Expected guard bar bottom {guardBarBottom} to be below data bar bottom {dataBarBottom}.");
    }

    [Fact]
    public void Generate_WithValidCode_PlacesHumanReadableDigitsInStandardZones()
    {
        const string code = "5901234123457";
        var layout = _layoutFactory.Create(code);
        using var bitmap = RenderBarcode(code);

        Assert.True(TextZoneContainsDarkPixels(bitmap, layout, layout.FirstDigit.StartModule, layout.FirstDigit.WidthModules));
        Assert.True(TextZoneContainsDarkPixels(bitmap, layout, layout.LeftDigits.StartModule, layout.LeftDigits.WidthModules));
        Assert.True(TextZoneContainsDarkPixels(bitmap, layout, layout.RightDigits.StartModule, layout.RightDigits.WidthModules));
    }

    [Theory]
    [InlineData("5067909540101")]
    [InlineData("5067909540102")]
    public void Generate_WithInvalidChecksumCode_CreatesBarcodeImage(string code)
    {
        using var bitmap = RenderBarcode(code);

        Assert.True(bitmap.Width > 0);
        Assert.True(bitmap.Height > 0);
    }

    private SKBitmap RenderBarcode(string code)
    {
        var outputDirectory = Path.Combine(Path.GetTempPath(), $"barcode-generator-cli-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(outputDirectory);

        try
        {
            var imagePath = _generator.Generate(code, outputDirectory);
            var bitmap = SKBitmap.Decode(imagePath);

            Assert.NotNull(bitmap);
            return bitmap!;
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }

    [Fact]
    public void Generate_WithCode128Content_CreatesBarcodeImageAndSanitizedFileName()
    {
        const string content = "ABC:123/45?";
        var outputDirectory = Path.Combine(Path.GetTempPath(), $"barcode-generator-cli-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(outputDirectory);

        try
        {
            var imagePath = _generator.Generate(BarcodeKind.Code128, content, outputDirectory);
            using var bitmap = SKBitmap.Decode(imagePath);

            Assert.NotNull(bitmap);
            Assert.True(bitmap!.Width > 0);
            Assert.True(bitmap.Height > 0);
            Assert.StartsWith("code128-", Path.GetFileName(imagePath), StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(':', Path.GetFileName(imagePath));
            Assert.DoesNotContain('/', Path.GetFileName(imagePath));
            Assert.DoesNotContain('?', Path.GetFileName(imagePath));
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, recursive: true);
            }
        }
    }

    private static int FindBottomBlackPixel(SKBitmap bitmap, int x, int maxY)
    {
        for (var y = Math.Min(maxY, bitmap.Height) - 1; y >= 0; y--)
        {
            if (IsBlack(bitmap.GetPixel(x, y)))
            {
                return y;
            }
        }

        return -1;
    }

    private static bool IsWhite(SKColor color)
    {
        return color.Red >= 250 && color.Green >= 250 && color.Blue >= 250 && color.Alpha == 255;
    }

    private static bool IsBlack(SKColor color)
    {
        return color.Red <= 5 && color.Green <= 5 && color.Blue <= 5 && color.Alpha == 255;
    }

    private static bool ColumnContainsDarkPixel(SKBitmap bitmap, int x, int startY, int endY)
    {
        for (var y = startY; y < Math.Min(endY, bitmap.Height); y++)
        {
            var color = bitmap.GetPixel(x, y);
            if (color.Alpha > 0 && color.Red < 220 && color.Green < 220 && color.Blue < 220)
            {
                return true;
            }
        }

        return false;
    }

    private static bool TextZoneContainsDarkPixels(SKBitmap bitmap, Ean13SymbolLayout layout, int startModule, int widthModules)
    {
        var startX = startModule * layout.ModuleWidthPixels;
        var endX = Math.Min(bitmap.Width, (startModule + widthModules) * layout.ModuleWidthPixels);
        var startY = bitmap.Height - (layout.BottomMarginModules + layout.TextHeightModules) * layout.ModuleWidthPixels;
        var endY = bitmap.Height - (layout.BottomMarginModules * layout.ModuleWidthPixels);

        for (var x = startX; x < endX; x++)
        {
            if (ColumnContainsDarkPixel(bitmap, x, startY, endY))
            {
                return true;
            }
        }

        return false;
    }
}
