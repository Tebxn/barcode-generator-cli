using BarcodeGeneratorCli.Models;

namespace BarcodeGeneratorCli.Services;

public interface IBarcodeInputHandler
{
    BarcodeKind Kind { get; }

    string DisplayName { get; }

    string InputLabel { get; }

    BarcodeInputResult Process(string? rawInput);
}
