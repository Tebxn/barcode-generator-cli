namespace BarcodeGeneratorCli.Services;

public sealed class OutputDirectoryProvider
{
    public string GetOutputDirectory()
    {
        var documentsDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        if (string.IsNullOrWhiteSpace(documentsDirectory))
        {
            throw new InvalidOperationException("The Documents folder could not be resolved.");
        }

        var outputDirectory = Path.Combine(documentsDirectory, "barcode-images");
        Directory.CreateDirectory(outputDirectory);

        return outputDirectory;
    }
}
