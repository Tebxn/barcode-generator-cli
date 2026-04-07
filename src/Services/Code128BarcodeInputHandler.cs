using BarcodeGeneratorCli.Models;

namespace BarcodeGeneratorCli.Services;

public sealed class Code128BarcodeInputHandler : IBarcodeInputHandler
{
    private readonly Code128Service _code128Service;

    public Code128BarcodeInputHandler()
        : this(new Code128Service())
    {
    }

    public Code128BarcodeInputHandler(Code128Service code128Service)
    {
        _code128Service = code128Service;
    }

    public BarcodeKind Kind => BarcodeKind.Code128;

    public string DisplayName => "Code 128";

    public string InputLabel => "Text";

    public BarcodeInputResult Process(string? rawInput)
    {
        return _code128Service.Process(rawInput);
    }
}
