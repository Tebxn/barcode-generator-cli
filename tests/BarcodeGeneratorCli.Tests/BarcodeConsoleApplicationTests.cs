using BarcodeGeneratorCli.Application;
using BarcodeGeneratorCli.Services;
using Xunit;

namespace BarcodeGeneratorCli.Tests;

public sealed class BarcodeConsoleApplicationTests
{
    [Fact]
    public void Run_WithInvalidChecksumThirteenDigits_WritesWarningBeforeSuccessMessage()
    {
        using var input = new StringReader("5067909540102" + Environment.NewLine);
        using var output = new StringWriter();
        var application = new BarcodeConsoleApplication(
            new Ean13Service(),
            _ => @"C:\temp\ean13-5067909540102.png",
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.Contains("Warning: The supplied 13-digit code does not have a valid EAN-13 checksum and was accepted under the non-standard checksum exception policy.", consoleOutput);
        Assert.Contains("Success: Barcode generated for 5067909540102.", consoleOutput);
    }

    [Fact]
    public void Run_WithTwelveDigits_DoesNotWriteChecksumExceptionWarning()
    {
        using var input = new StringReader("590123412345" + Environment.NewLine);
        using var output = new StringWriter();
        var application = new BarcodeConsoleApplication(
            new Ean13Service(),
            _ => @"C:\temp\ean13-5901234123457.png",
            input,
            output);

        var exitCode = application.Run();
        var consoleOutput = output.ToString();

        Assert.Equal(0, exitCode);
        Assert.DoesNotContain("non-standard checksum exception policy", consoleOutput);
        Assert.Contains("Success: Barcode generated for 5901234123457.", consoleOutput);
    }
}
