using BarcodeGeneratorCli.Services;
using Xunit;

namespace BarcodeGeneratorCli.Tests;

public sealed class Ean13ServiceTests
{
    private readonly Ean13Service _service = new();

    [Fact]
    public void Process_WithTwelveDigits_ComputesExpectedEan13Code()
    {
        var result = _service.Process("590123412345");

        Assert.True(result.IsSuccess);
        Assert.Equal("5901234123457", result.Code);
        Assert.Null(result.WarningMessage);
    }

    [Fact]
    public void Process_WithThirteenDigits_AcceptsCodeAsEntered()
    {
        var result = _service.Process("5901234123457");

        Assert.True(result.IsSuccess);
        Assert.Equal("5901234123457", result.Code);
        Assert.Equal("13-digit input accepted as entered.", result.Message);
        Assert.Null(result.WarningMessage);
    }

    [Theory]
    [InlineData("5901234123458")]
    [InlineData("5067909540101")]
    [InlineData("5067909540102")]
    [InlineData("5067909540201")]
    public void Process_WithInvalidChecksumThirteenDigits_AcceptsCodeAsEntered(string input)
    {
        var result = _service.Process(input);

        Assert.True(result.IsSuccess);
        Assert.Equal(input, result.Code);
        Assert.Equal("13-digit input accepted as entered.", result.Message);
        Assert.Equal("Warning: The supplied 13-digit code does not have a valid EAN-13 checksum and was accepted under the non-standard checksum exception policy.", result.WarningMessage);
    }

    [Theory]
    [InlineData("ABC123")]
    [InlineData("50679095402A")]
    public void Process_WithNonNumericInput_RejectsValue(string input)
    {
        var result = _service.Process(input);

        Assert.False(result.IsSuccess);
        Assert.Equal("Input must contain digits only.", result.Message);
        Assert.Null(result.Code);
    }

    [Theory]
    [InlineData("12345678901")]
    [InlineData("12345678901234")]
    public void Process_WithInvalidLength_RejectsValue(string input)
    {
        var result = _service.Process(input);

        Assert.False(result.IsSuccess);
        Assert.Equal("Input must be 12 or 13 digits long.", result.Message);
        Assert.Null(result.Code);
    }
}
