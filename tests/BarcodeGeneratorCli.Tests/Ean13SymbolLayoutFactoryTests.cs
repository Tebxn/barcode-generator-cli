using BarcodeGeneratorCli.Services;
using Xunit;

namespace BarcodeGeneratorCli.Tests;

public sealed class Ean13SymbolLayoutFactoryTests
{
    private readonly Ean13SymbolLayoutFactory _factory = new();

    [Fact]
    public void Create_WithValidCode_ProducesRetailEan13ModuleLayout()
    {
        var layout = _factory.Create("5901234123457");

        Assert.Equal("5901234123457", layout.Code);
        Assert.Equal(95, layout.SymbolBodyModules);
        Assert.Equal(11, layout.QuietZoneLeftModules);
        Assert.Equal(7, layout.QuietZoneRightModules);
        Assert.Equal(113, layout.TotalSymbolWidthModules);
        Assert.Equal("101", layout.BodyPattern[..3]);
        Assert.Equal("01010", layout.BodyPattern.Substring(45, 5));
        Assert.Equal("101", layout.BodyPattern[^3..]);
    }

    [Fact]
    public void Create_WithValidCode_SplitsHumanReadableTextIntoStandardZones()
    {
        var layout = _factory.Create("5901234123457");

        Assert.Equal("5", layout.FirstDigit.Text);
        Assert.Equal("901234", layout.LeftDigits.Text);
        Assert.Equal("123457", layout.RightDigits.Text);
        Assert.Equal(0, layout.FirstDigit.StartModule);
        Assert.Equal(layout.QuietZoneLeftModules + 3, layout.LeftDigits.StartModule);
        Assert.Equal(layout.QuietZoneLeftModules + 50, layout.RightDigits.StartModule);
        Assert.Equal(layout.QuietZoneLeftModules, layout.FirstDigit.WidthModules);
        Assert.Equal(42, layout.LeftDigits.WidthModules);
        Assert.Equal(42, layout.RightDigits.WidthModules);
    }

    [Theory]
    [InlineData("5067909540101")]
    [InlineData("5067909540102")]
    [InlineData("5067909540201")]
    public void Create_WithInvalidChecksumCode_BuildsLayoutForCodeAsEntered(string code)
    {
        var layout = _factory.Create(code);

        Assert.Equal(code, layout.Code);
        Assert.Equal(95, layout.BodyPattern.Length);
    }
}
