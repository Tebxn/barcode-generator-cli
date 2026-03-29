namespace BarcodeGeneratorCli.Models;

public sealed record Ean13ProcessResult(bool IsSuccess, string? Code, string Message, string? WarningMessage = null);
