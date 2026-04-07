using BarcodeGeneratorCli.Models;

namespace BarcodeGeneratorCli.Services;

public sealed class Ean13BarcodeInputHandler : IBarcodeInputHandler
{
    private readonly Ean13Service _ean13Service;

    public Ean13BarcodeInputHandler()
        : this(new Ean13Service())
    {
    }

    public Ean13BarcodeInputHandler(Ean13Service ean13Service)
    {
        _ean13Service = ean13Service;
    }

    public BarcodeKind Kind => BarcodeKind.Ean13;

    public string DisplayName => "EAN-13";

    public string InputLabel => "Code";

    public BarcodeInputResult Process(string? rawInput)
    {
        var result = _ean13Service.Process(rawInput);
        return new BarcodeInputResult(result.IsSuccess, result.Code, result.Message, result.WarningMessage);
    }
}
