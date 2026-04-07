using BarcodeGeneratorCli.Services;
using Xunit;

namespace BarcodeGeneratorCli.Tests;

public sealed class Code128ServiceTests
{
    private readonly Code128Service _service = new();

    [Fact]
    public void Process_WithLettersDigitsAndSymbols_AcceptsInput()
    {
        var result = _service.Process("  ABC-123!?  ");

        Assert.True(result.IsSuccess);
        Assert.Equal("ABC-123!?", result.Value);
        Assert.Null(result.WarningMessage);
    }

    [Fact]
    public void Process_WithBlankInput_RejectsValue()
    {
        var result = _service.Process("   ");

        Assert.False(result.IsSuccess);
        Assert.Equal("Input is required.", result.Message);
        Assert.Null(result.Value);
    }

    [Fact]
    public void Process_WithNonAsciiInput_RejectsValue()
    {
        var result = _service.Process("ABC-123-ñ");

        Assert.False(result.IsSuccess);
        Assert.Equal("Code 128 input must use printable ASCII characters.", result.Message);
        Assert.Null(result.Value);
    }
}
