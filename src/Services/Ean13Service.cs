using BarcodeGeneratorCli.Models;

namespace BarcodeGeneratorCli.Services;

public sealed class Ean13Service
{
    private const int Ean13Length = 13;
    private const int Ean12Length = 12;

    public Ean13ProcessResult Process(string? rawInput)
    {
        var input = rawInput?.Trim();

        if (string.IsNullOrWhiteSpace(input))
        {
            return new Ean13ProcessResult(false, null, "Input is required.");
        }

        if (input.Any(character => !char.IsDigit(character)))
        {
            return new Ean13ProcessResult(false, null, "Input must contain digits only.");
        }

        return input.Length switch
        {
            Ean12Length => CreateFromTwelveDigits(input),
            Ean13Length => ValidateThirteenDigits(input),
            _ => new Ean13ProcessResult(false, null, "Input must be 12 or 13 digits long.")
        };
    }

    public int CalculateCheckDigit(string firstTwelveDigits)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstTwelveDigits);

        if (firstTwelveDigits.Length != Ean12Length || firstTwelveDigits.Any(character => !char.IsDigit(character)))
        {
            throw new ArgumentException("The value must contain exactly 12 numeric digits.", nameof(firstTwelveDigits));
        }

        var weightedSum = CalculateWeightedSum(firstTwelveDigits);

        return (10 - (weightedSum % 10)) % 10;
    }

    private Ean13ProcessResult CreateFromTwelveDigits(string input)
    {
        var checkDigit = CalculateCheckDigit(input);
        var fullCode = string.Concat(input, checkDigit);

        return new Ean13ProcessResult(true, fullCode, "Check digit calculated successfully.");
    }

    private Ean13ProcessResult ValidateThirteenDigits(string input)
    {
        // Application exception: accept 13-digit input as entered, even though standard EAN-13 requires a valid checksum.
        if (HasValidChecksum(input))
        {
            return new Ean13ProcessResult(true, input, "13-digit input accepted as entered.");
        }

        return new Ean13ProcessResult(
            true,
            input,
            "13-digit input accepted as entered.",
            "Warning: The supplied 13-digit code does not have a valid EAN-13 checksum and was accepted under the non-standard checksum exception policy.");
    }

    private bool HasValidChecksum(string input)
    {
        var expectedCheckDigit = CalculateCheckDigit(input[..Ean12Length]);
        return input[^1] - '0' == expectedCheckDigit;
    }

    private static int CalculateWeightedSum(string digits)
    {
        return digits
            .Select((character, index) => (character - '0') * (index % 2 == 0 ? 1 : 3))
            .Sum();
    }
}
