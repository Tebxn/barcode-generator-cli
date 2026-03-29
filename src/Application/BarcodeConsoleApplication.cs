using BarcodeGeneratorCli.Models;
using BarcodeGeneratorCli.Services;

namespace BarcodeGeneratorCli.Application;

public sealed class BarcodeConsoleApplication
{
    private readonly Ean13Service _ean13Service;
    private readonly Func<string, string> _generateBarcode;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public BarcodeConsoleApplication(
        Ean13Service ean13Service,
        BarcodeImageGenerator barcodeImageGenerator,
        OutputDirectoryProvider outputDirectoryProvider)
        : this(
            ean13Service,
            code => barcodeImageGenerator.Generate(code, outputDirectoryProvider.GetOutputDirectory()),
            Console.In,
            Console.Out)
    {
    }

    public BarcodeConsoleApplication(
        Ean13Service ean13Service,
        Func<string, string> generateBarcode,
        TextReader input,
        TextWriter output)
    {
        _ean13Service = ean13Service;
        _generateBarcode = generateBarcode;
        _input = input;
        _output = output;
    }

    public int Run()
    {
        _output.Write("Enter the code to generate the EAN-13 barcode: ");
        var rawInput = _input.ReadLine();

        var result = _ean13Service.Process(rawInput);
        if (!result.IsSuccess)
        {
            _output.WriteLine($"Failed: {result.Message}");
            return 1;
        }

        try
        {
            var imagePath = _generateBarcode(result.Code!);

            if (!string.IsNullOrWhiteSpace(result.WarningMessage))
            {
                _output.WriteLine(result.WarningMessage);
            }

            _output.WriteLine($"Success: Barcode generated for {result.Code}.");
            _output.WriteLine($"Saved to: {imagePath}");
            return 0;
        }
        catch (Exception exception)
        {
            _output.WriteLine($"Failed: {exception.Message}");
            return 1;
        }
    }
}
