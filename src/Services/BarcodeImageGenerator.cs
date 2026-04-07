using BarcodeGeneratorCli.Models;
using SkiaSharp;

namespace BarcodeGeneratorCli.Services;

public sealed class BarcodeImageGenerator
{
    private readonly IReadOnlyDictionary<BarcodeKind, IBarcodeRenderer> _renderers;

    public BarcodeImageGenerator()
        : this(new IBarcodeRenderer[]
        {
            new Ean13BarcodeRenderer(),
            new Code128BarcodeRenderer()
        })
    {
    }

    public BarcodeImageGenerator(params IBarcodeRenderer[] renderers)
        : this((IEnumerable<IBarcodeRenderer>)renderers)
    {
    }

    public BarcodeImageGenerator(IEnumerable<IBarcodeRenderer> renderers)
    {
        _renderers = renderers.ToDictionary(renderer => renderer.Kind);
    }

    public string Generate(string ean13Code, string outputDirectory)
    {
        return Generate(BarcodeKind.Ean13, ean13Code, outputDirectory);
    }

    public string Generate(BarcodeKind kind, string content, string outputDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);

        var renderer = ResolveRenderer(kind);

        var fileName = $"{renderer.FileNamePrefix}-{SanitizeFileNameSegment(content)}-{DateTime.Now:yyyyMMdd-HHmmss}.png";
        var outputPath = Path.Combine(outputDirectory, fileName);

        using var barcodeBitmap = renderer.Render(content);
        using var image = SKImage.FromBitmap(barcodeBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.Open(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);

        data.SaveTo(stream);
        return outputPath;
    }

    private IBarcodeRenderer ResolveRenderer(BarcodeKind kind)
    {
        if (_renderers.TryGetValue(kind, out var renderer))
        {
            return renderer;
        }

        throw new InvalidOperationException($"No renderer is registered for {kind}.");
    }

    private static string SanitizeFileNameSegment(string value)
    {
        var sanitizedCharacters = value
            .Trim()
            .Select(character => char.IsLetterOrDigit(character) || character is '-' or '_' ? character : '-')
            .ToArray();

        var sanitized = string.Join(
            '-',
            new string(sanitizedCharacters)
                .Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        if (string.IsNullOrWhiteSpace(sanitized))
        {
            return "barcode";
        }

        return sanitized.Length <= 48
            ? sanitized
            : sanitized[..48];
    }
}
