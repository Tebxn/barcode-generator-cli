# Barcode Generator CLI

`barcode-generator-cli` is a Windows-focused .NET 10 console app that generates PNG barcode images.

## Features

- Supports `EAN-13` and `Code 128`
- Prompts for a barcode format first, then asks for the code or text
- Renders EAN-13 with a custom standards-based layout, including guard bars, quiet zones, and human-readable digits
- Renders real Code 128 barcodes through `ZXing.Net.Bindings.SkiaSharp`
- Saves output to `%USERPROFILE%\Documents\barcode-images`
- Uses filesystem-safe output names for generated files

## Requirements

- Windows
- .NET 10 SDK

## Project Layout

```text
src/
  Application/
  Models/
  Services/
  Program.cs
  BarcodeGenerator.Cli.csproj
tests/
  BarcodeGeneratorCli.Tests/
artifacts/
  single-exe/
```

## Build

```powershell
dotnet build .\src\BarcodeGenerator.Cli.csproj
```

## Run

```powershell
dotnet run --project .\src\BarcodeGenerator.Cli.csproj
```

The app is interactive only. It does not accept the barcode value as a command-line argument.

## Usage Flow

When the app starts, it prompts for a format:

```text
Barcode generator
Choose a format, enter a value, or q to quit.
Select barcode format:
1. EAN-13
2. Code 128
Format:
```

After selecting a format:

- `EAN-13` prompts with `Code:`
- `Code 128` prompts with `Text:`
- Enter `q`, `quit`, or `exit` at either prompt to close the app

## Input Rules

### EAN-13

- Accepts `12` or `13` digits only
- For `12` digits, the app calculates the check digit and generates the full 13-digit code
- For `13` digits, the app generates the barcode exactly as entered
- If a 13-digit value has an invalid checksum, the app still accepts it and prints a warning

Example:

```text
Input: 590123412345
Generated code: 5901234123457
```

### Code 128

- Accepts printable ASCII characters only
- Trims leading and trailing whitespace before generation
- Rejects control characters and non-ASCII characters

Example:

```text
Input: ABC-123!?
```

## Output

- Output folder: `%USERPROFILE%\Documents\barcode-images`
- EAN-13 file pattern: `ean13-{code}-{timestamp}.png`
- Code 128 file pattern: `code128-{sanitized-text}-{timestamp}.png`
- Code 128 filenames replace unsafe characters with `-` and may be shortened for safety

Example success messages:

```text
Success: EAN-13 barcode generated for 5901234123457.
Saved to: C:\Users\you\Documents\barcode-images\ean13-5901234123457-20260407-120000.png
```

```text
Success: Code 128 barcode generated for ABC-123!?.
Saved to: C:\Users\you\Documents\barcode-images\code128-ABC-123-20260407-120000.png
```

If an EAN-13 checksum is invalid but accepted, the app also prints:

```text
Warning: The supplied 13-digit code does not have a valid EAN-13 checksum and was accepted under the non-standard checksum exception policy.
```

## Tests

```powershell
dotnet test .\tests\BarcodeGeneratorCli.Tests\BarcodeGeneratorCli.Tests.csproj
```

The tests cover:

- EAN-13 validation and check digit handling
- Code 128 input validation
- Interactive console flow
- PNG rendering and output filename behavior

## Publish a Single-File Windows Build

```powershell
dotnet publish .\src\BarcodeGenerator.Cli.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o .\artifacts\single-exe
```

The published Windows executable is written to `artifacts\single-exe`.
