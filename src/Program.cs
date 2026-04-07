using BarcodeGeneratorCli.Application;
using BarcodeGeneratorCli.Models;
using BarcodeGeneratorCli.Services;

var application = new BarcodeConsoleApplication(
    new IBarcodeInputHandler[]
    {
        new Ean13BarcodeInputHandler(new Ean13Service()),
        new Code128BarcodeInputHandler(new Code128Service())
    },
    new BarcodeImageGenerator(
        new Ean13BarcodeRenderer(new Ean13SymbolLayoutFactory()),
        new Code128BarcodeRenderer()),
    new OutputDirectoryProvider());

return application.Run();
