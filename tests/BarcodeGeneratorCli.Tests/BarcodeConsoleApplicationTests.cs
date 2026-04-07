using BarcodeGeneratorCli.Application;
using BarcodeGeneratorCli.Models;
using BarcodeGeneratorCli.Services;
using Xunit;

namespace BarcodeGeneratorCli.Tests;

public sealed class BarcodeConsoleApplicationTests
{
    private static readonly IBarcodeInputHandler[] InputHandlers =
    [
        new Ean13BarcodeInputHandler(new Ean13Service()),
        new Code128BarcodeInputHandler(new Code128Service())
    ];

    [Fact]
    public void Run_WithInvalidChecksumThirteenDigits_WritesWarningBeforeSuccessMessage()
    {
        using var input = new StringReader("1" + Environment.NewLine + "5067909540102" + Environment.NewLine + "q" + Environment.NewLine);
        using var output = new StringWriter();
        var application = new BarcodeConsoleApplication(
            InputHandlers,
            (_, _) => @"C:\temp\ean13-5067909540102.png",
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.Contains("Warning: The supplied 13-digit code does not have a valid EAN-13 checksum and was accepted under the non-standard checksum exception policy.", consoleOutput);
        Assert.Contains("Success: EAN-13 barcode generated for 5067909540102.", consoleOutput);
    }

    [Fact]
    public void Run_WithTwelveDigits_DoesNotWriteChecksumExceptionWarning()
    {
        using var input = new StringReader("1" + Environment.NewLine + "590123412345" + Environment.NewLine + "q" + Environment.NewLine);
        using var output = new StringWriter();
        var application = new BarcodeConsoleApplication(
            InputHandlers,
            (_, _) => @"C:\temp\ean13-5901234123457.png",
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.DoesNotContain("non-standard checksum exception policy", consoleOutput);
        Assert.Contains("Success: EAN-13 barcode generated for 5901234123457.", consoleOutput);
    }

    [Fact]
    public void Run_WithMultipleCodes_ProcessesEachUntilQuitCommand()
    {
        using var input = new StringReader(
            "1" + Environment.NewLine +
            "590123412345" + Environment.NewLine +
            "1" + Environment.NewLine +
            "5067909540102" + Environment.NewLine +
            "exit" + Environment.NewLine);
        using var output = new StringWriter();
        var generatedCodes = new List<(BarcodeKind Kind, string Value)>();
        var application = new BarcodeConsoleApplication(
            InputHandlers,
            (kind, code) =>
            {
                generatedCodes.Add((kind, code));
                return $@"C:\temp\ean13-{code}.png";
            },
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.Equal([(BarcodeKind.Ean13, "5901234123457"), (BarcodeKind.Ean13, "5067909540102")], generatedCodes);
        Assert.Contains("Success: EAN-13 barcode generated for 5901234123457.", consoleOutput);
        Assert.Contains("Success: EAN-13 barcode generated for 5067909540102.", consoleOutput);
    }

    [Fact]
    public void Run_WithInvalidInput_KeepsRunningUntilQuitCommand()
    {
        using var input = new StringReader(
            "1" + Environment.NewLine +
            "abc" + Environment.NewLine +
            "1" + Environment.NewLine +
            "590123412345" + Environment.NewLine +
            "q" + Environment.NewLine);
        using var output = new StringWriter();
        var application = new BarcodeConsoleApplication(
            InputHandlers,
            (_, _) => @"C:\temp\ean13-5901234123457.png",
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.Contains("Failed:", consoleOutput);
        Assert.Contains("Success: EAN-13 barcode generated for 5901234123457.", consoleOutput);
    }

    [Fact]
    public void Run_WithCode128Selection_GeneratesCode128Barcode()
    {
        using var input = new StringReader("2" + Environment.NewLine + "ABC-123!?" + Environment.NewLine + "q" + Environment.NewLine);
        using var output = new StringWriter();
        var generatedBarcodes = new List<(BarcodeKind Kind, string Value)>();
        var application = new BarcodeConsoleApplication(
            InputHandlers,
            (kind, value) =>
            {
                generatedBarcodes.Add((kind, value));
                return @"C:\temp\code128-ABC-123.png";
            },
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.Equal([(BarcodeKind.Code128, "ABC-123!?")], generatedBarcodes);
        Assert.Contains("Success: Code 128 barcode generated for ABC-123!?", consoleOutput);
    }

    [Fact]
    public void Run_WithUnknownFormat_KeepsPromptingUntilAValidSelectionIsEntered()
    {
        using var input = new StringReader(
            "9" + Environment.NewLine +
            "2" + Environment.NewLine +
            "HELLO-128" + Environment.NewLine +
            "q" + Environment.NewLine);
        using var output = new StringWriter();
        var application = new BarcodeConsoleApplication(
            InputHandlers,
            (_, _) => @"C:\temp\code128-HELLO-128.png",
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.Contains("Failed: Unknown format selection.", consoleOutput);
        Assert.Contains("Success: Code 128 barcode generated for HELLO-128.", consoleOutput);
    }
}
