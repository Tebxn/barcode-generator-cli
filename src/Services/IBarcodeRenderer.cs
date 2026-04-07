using BarcodeGeneratorCli.Models;
using SkiaSharp;

namespace BarcodeGeneratorCli.Services;

public interface IBarcodeRenderer
{
    BarcodeKind Kind { get; }

    string FileNamePrefix { get; }

    SKBitmap Render(string content);
}
