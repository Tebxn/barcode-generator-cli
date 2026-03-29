# Barcode Generator CLI

`barcode-generator-cli` is a .NET 10 console application that creates EAN-13 barcode images as PNG files.

## What It Does

- Prompts the user in English for a code.
- Accepts numeric input only.
- Accepts either 12 digits or 13 digits.
- Calculates the EAN-13 check digit when the input has 12 digits.
- Accepts 13-digit numeric input as entered, including values whose checksum would be invalid in standard EAN-13.
- Generates a retail-style EAN-13 PNG with quiet zones, guard bars, and the barcode digits shown in standard positions below the symbol.
- Saves images to `%USERPROFILE%\Documents\barcode-images`.
- Prints clear success or failure feedback in the console.

## Technical Notes

- Target framework: `.NET 10`
- Barcode package: `ZXing.Net.Bindings.SkiaSharp`
- Encoding: application code builds the 95-module EAN-13 body so this CLI can accept its 13-digit checksum exception while still computing 12-digit check digits
- Image rendering: `SkiaSharp` with a custom module-based renderer for the final PNG
- Human-readable text: prefers `OCR-B` when the font is available; otherwise falls back to a common sans-serif system font
- The application keeps `Program.cs` thin and separates EAN-13 logic from image generation logic.

## Project Structure

```text
src/
  Application/
    BarcodeConsoleApplication.cs
  Models/
    Ean13ProcessResult.cs
  Services/
    BarcodeImageGenerator.cs
    Ean13Service.cs
    OutputDirectoryProvider.cs
  Program.cs
  BarcodeGenerator.Cli.csproj
```

## Requirements

- Windows
- .NET 10 SDK installed

## Build

Run the build from the repository root:

```powershell
dotnet build .\src\BarcodeGenerator.Cli.csproj
```

## Test

Run the unit tests from the repository root:

```powershell
dotnet test .\tests\BarcodeGeneratorCli.Tests\BarcodeGeneratorCli.Tests.csproj
```

## Run

Run the application:

```powershell
dotnet run --project .\src\BarcodeGenerator.Cli.csproj
```

The console prompt is:

```text
Enter the code to generate the EAN-13 barcode:
```

The application currently reads the barcode value from interactive console input only. It does not accept the code as a command-line argument.

## Input Rules

- `12 digits`: the application calculates the EAN-13 check digit and generates the barcode.
- `13 digits`: the application generates the barcode exactly as entered, even if the checksum is not valid by the EAN-13 standard.
- When a 13-digit value is accepted through this non-standard checksum exception, the console prints a warning before the success message.
- Non-numeric input fails.
- Any length other than 12 or 13 digits fails.

This checksum exception is intentional for this application only. Standard EAN-13 requires the 13th digit to match the checksum calculated from the first 12 digits.

## Output

- Output folder: `Documents\barcode-images`
- File name pattern: `ean13-{code}-{timestamp}.png`
- For an invalid-checksum 13-digit input accepted under the exception policy, the console also writes:

```text
Warning: The supplied 13-digit code does not have a valid EAN-13 checksum and was accepted under the non-standard checksum exception policy.
```

## Example

Input:

```text
590123412345
```

Generated EAN-13 code:

```text
5901234123457
```

13-digit examples accepted by this application, including checksum exceptions:

```text
5067909540101
5067909540102
5067909540201
```

## Error Handling

The application returns clear messages for:

- missing input
- non-numeric input
- invalid input length
- unexpected file generation errors
