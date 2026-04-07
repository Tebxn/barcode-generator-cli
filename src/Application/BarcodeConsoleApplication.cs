using BarcodeGeneratorCli.Models;
using BarcodeGeneratorCli.Services;

namespace BarcodeGeneratorCli.Application;

public sealed class BarcodeConsoleApplication
{
    private static readonly string[] ExitCommands = ["q", "quit", "exit"];

    private readonly IReadOnlyList<IBarcodeInputHandler> _inputHandlers;
    private readonly Func<BarcodeKind, string, string> _generateBarcode;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public BarcodeConsoleApplication(
        IEnumerable<IBarcodeInputHandler> inputHandlers,
        BarcodeImageGenerator barcodeImageGenerator,
        OutputDirectoryProvider outputDirectoryProvider)
        : this(
            inputHandlers,
            (kind, code) => barcodeImageGenerator.Generate(kind, code, outputDirectoryProvider.GetOutputDirectory()),
            Console.In,
            Console.Out)
    {
    }

    public BarcodeConsoleApplication(
        IEnumerable<IBarcodeInputHandler> inputHandlers,
        Func<BarcodeKind, string, string> generateBarcode,
        TextReader input,
        TextWriter output)
    {
        _inputHandlers = inputHandlers.OrderBy(handler => (int)handler.Kind).ToArray();
        _generateBarcode = generateBarcode;
        _input = input;
        _output = output;
    }

    public int Run()
    {
        _output.WriteLine("Barcode generator");
        _output.WriteLine("Choose a format, enter a value, or q to quit.");

        while (true)
        {
            var selectedHandler = PromptForFormat();
            if (selectedHandler is null)
            {
                return 0;
            }

            _output.Write($"{selectedHandler.InputLabel}: ");
            var rawInput = _input.ReadLine();

            if (rawInput is null)
            {
                _output.WriteLine();
                return 0;
            }

            if (IsExitCommand(rawInput))
            {
                return 0;
            }

            var result = selectedHandler.Process(rawInput);
            if (!result.IsSuccess)
            {
                _output.WriteLine($"Failed: {result.Message}");
                continue;
            }

            try
            {
                var imagePath = _generateBarcode(selectedHandler.Kind, result.Value!);

                if (!string.IsNullOrWhiteSpace(result.WarningMessage))
                {
                    _output.WriteLine(result.WarningMessage);
                }

                _output.WriteLine($"Success: {selectedHandler.DisplayName} barcode generated for {result.Value}.");
                _output.WriteLine($"Saved to: {imagePath}");
                _output.WriteLine();
            }
            catch (Exception exception)
            {
                _output.WriteLine($"Failed: {exception.Message}");
                _output.WriteLine();
            }
        }
    }

    private IBarcodeInputHandler? PromptForFormat()
    {
        while (true)
        {
            _output.WriteLine("Select barcode format:");

            foreach (var handler in _inputHandlers)
            {
                _output.WriteLine($"{(int)handler.Kind}. {handler.DisplayName}");
            }

            _output.Write("Format: ");
            var selection = _input.ReadLine();

            if (selection is null)
            {
                _output.WriteLine();
                return null;
            }

            if (IsExitCommand(selection))
            {
                return null;
            }

            if (int.TryParse(selection.Trim(), out var selectedValue))
            {
                var selectedHandler = _inputHandlers.FirstOrDefault(handler => (int)handler.Kind == selectedValue);
                if (selectedHandler is not null)
                {
                    return selectedHandler;
                }
            }

            _output.WriteLine("Failed: Unknown format selection.");
            _output.WriteLine();
        }
    }

    private static bool IsExitCommand(string rawInput)
    {
        return ExitCommands.Contains(rawInput.Trim(), StringComparer.OrdinalIgnoreCase);
    }
}
