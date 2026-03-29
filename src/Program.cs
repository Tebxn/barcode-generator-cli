using BarcodeGeneratorCli.Application;
using BarcodeGeneratorCli.Services;

var application = new BarcodeConsoleApplication(
    new Ean13Service(),
    new BarcodeImageGenerator(new Ean13SymbolLayoutFactory()),
    new OutputDirectoryProvider());

return application.Run();
