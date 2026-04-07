namespace BarcodeGeneratorCli.Models;

public sealed record BarcodeInputResult(bool IsSuccess, string? Value, string Message, string? WarningMessage = null);
