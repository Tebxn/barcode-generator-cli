using BarcodeGeneratorCli.Models;
namespace BarcodeGeneratorCli.Services;

public sealed class Ean13SymbolLayoutFactory
{
    private readonly Ean13Service _ean13Service;

    private static readonly string[] LeftOddPatterns =
    [
        "0001101", "0011001", "0010011", "0111101", "0100011",
        "0110001", "0101111", "0111011", "0110111", "0001011"
    ];

    private static readonly string[] LeftEvenPatterns =
    [
        "0100111", "0110011", "0011011", "0100001", "0011101",
        "0111001", "0000101", "0010001", "0001001", "0010111"
    ];

    private static readonly string[] RightPatterns =
    [
        "1110010", "1100110", "1101100", "1000010", "1011100",
        "1001110", "1010000", "1000100", "1001000", "1110100"
    ];

    private static readonly string[] LeftParityPatterns =
    [
        "LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG",
        "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"
    ];

    public Ean13SymbolLayoutFactory()
        : this(new Ean13Service())
    {
    }

    public Ean13SymbolLayoutFactory(Ean13Service ean13Service)
    {
        _ean13Service = ean13Service;
    }

    public Ean13SymbolLayout Create(string ean13Code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ean13Code);

        var validationResult = _ean13Service.Process(ean13Code);
        if (!validationResult.IsSuccess || validationResult.Code is null || validationResult.Code.Length != 13)
        {
            throw new ArgumentException(validationResult.Message, nameof(ean13Code));
        }

        var bodyPattern = BuildBodyPattern(validationResult.Code);
        if (bodyPattern.Length != Ean13SymbolLayout.RequiredBodyModules)
        {
            throw new InvalidOperationException(
                $"Encoded {bodyPattern.Length} modules for EAN-13; expected {Ean13SymbolLayout.RequiredBodyModules}.");
        }

        return new Ean13SymbolLayout(
            validationResult.Code,
            bodyPattern,
            new Ean13TextPlacement(validationResult.Code[..1], 0, Ean13SymbolLayout.DefaultQuietZoneLeftModules),
            new Ean13TextPlacement(validationResult.Code.Substring(1, 6), Ean13SymbolLayout.DefaultQuietZoneLeftModules + 3, 42),
            new Ean13TextPlacement(validationResult.Code.Substring(7, 6), Ean13SymbolLayout.DefaultQuietZoneLeftModules + 50, 42));
    }

    private static string BuildBodyPattern(string ean13Code)
    {
        var leftParityPattern = LeftParityPatterns[ean13Code[0] - '0'];
        var leftDigits = string.Concat(
            Enumerable.Range(1, 6)
                .Select(index => EncodeLeftDigit(ean13Code[index], leftParityPattern[index - 1])));
        var rightDigits = string.Concat(
            Enumerable.Range(7, 6)
                .Select(index => RightPatterns[ean13Code[index] - '0']));

        return string.Concat("101", leftDigits, "01010", rightDigits, "101");
    }

    private static string EncodeLeftDigit(char digitCharacter, char parity)
    {
        var digit = digitCharacter - '0';
        return parity == 'G' ? LeftEvenPatterns[digit] : LeftOddPatterns[digit];
    }
}
