using BarcodeGeneratorCli.Models;

namespace BarcodeGeneratorCli.Services;

public sealed class Code128Service
{
    public BarcodeInputResult Process(string? rawInput)
    {
        var input = rawInput?.Trim();

        if (string.IsNullOrWhiteSpace(input))
        {
            return new BarcodeInputResult(false, null, "Input is required.");
        }

        if (input.Any(character => character < ' ' || character > '~'))
        {
            return new BarcodeInputResult(false, null, "Code 128 input must use printable ASCII characters.");
        }

        return new BarcodeInputResult(true, input, "Input accepted.");
    }
}
