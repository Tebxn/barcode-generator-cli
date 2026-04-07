using BarcodeGeneratorCli.Models;
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;

namespace BarcodeGeneratorCli.Services;

public sealed class Code128BarcodeRenderer : IBarcodeRenderer
{
    public BarcodeKind Kind => BarcodeKind.Code128;

    public string FileNamePrefix => "code128";

    public SKBitmap Render(string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        var writer = new BarcodeWriter
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = 640,
                Height = 220,
                Margin = 12,
                PureBarcode = false
            }
        };

        return writer.Write(content);
    }
}
