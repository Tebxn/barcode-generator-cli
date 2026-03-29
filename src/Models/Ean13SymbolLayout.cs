namespace BarcodeGeneratorCli.Models;

public sealed class Ean13SymbolLayout
{
    public const int DefaultModuleWidthPixels = 4;
    public const int DefaultQuietZoneLeftModules = 11;
    public const int DefaultQuietZoneRightModules = 7;
    public const int DefaultTopMarginModules = 2;
    public const int DefaultNormalBarHeightModules = 50;
    public const int DefaultGuardExtensionModules = 5;
    public const int DefaultTextGapModules = 1;
    public const int DefaultTextHeightModules = 9;
    public const int DefaultBottomMarginModules = 2;
    public const int RequiredBodyModules = 95;

    public Ean13SymbolLayout(
        string code,
        string bodyPattern,
        Ean13TextPlacement firstDigit,
        Ean13TextPlacement leftDigits,
        Ean13TextPlacement rightDigits)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(bodyPattern);

        if (bodyPattern.Length != RequiredBodyModules)
        {
            throw new ArgumentException($"The EAN-13 body pattern must contain exactly {RequiredBodyModules} modules.", nameof(bodyPattern));
        }

        if (bodyPattern.Any(module => module is not ('0' or '1')))
        {
            throw new ArgumentException("The EAN-13 body pattern must contain binary module values only.", nameof(bodyPattern));
        }

        Code = code;
        BodyPattern = bodyPattern;
        FirstDigit = firstDigit;
        LeftDigits = leftDigits;
        RightDigits = rightDigits;
    }

    public string Code { get; }

    public string BodyPattern { get; }

    public Ean13TextPlacement FirstDigit { get; }

    public Ean13TextPlacement LeftDigits { get; }

    public Ean13TextPlacement RightDigits { get; }

    public int ModuleWidthPixels => DefaultModuleWidthPixels;

    public int SymbolBodyModules => RequiredBodyModules;

    public int QuietZoneLeftModules => DefaultQuietZoneLeftModules;

    public int QuietZoneRightModules => DefaultQuietZoneRightModules;

    public int TopMarginModules => DefaultTopMarginModules;

    public int NormalBarHeightModules => DefaultNormalBarHeightModules;

    public int GuardExtensionModules => DefaultGuardExtensionModules;

    public int TextGapModules => DefaultTextGapModules;

    public int TextHeightModules => DefaultTextHeightModules;

    public int BottomMarginModules => DefaultBottomMarginModules;

    public int TotalSymbolWidthModules => QuietZoneLeftModules + SymbolBodyModules + QuietZoneRightModules;

    public int TotalWidthPixels => TotalSymbolWidthModules * ModuleWidthPixels;

    public int TotalHeightPixels =>
        (TopMarginModules + NormalBarHeightModules + GuardExtensionModules + TextGapModules + TextHeightModules + BottomMarginModules) * ModuleWidthPixels;

    public bool IsGuardBarModule(int bodyModuleIndex)
    {
        return bodyModuleIndex is >= 0 and < 3
            || bodyModuleIndex is >= 45 and < 50
            || bodyModuleIndex is >= 92 and < 95;
    }
}
