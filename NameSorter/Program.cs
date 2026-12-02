using Microsoft.Extensions.Configuration;
using NameSorter;
using NameSorter.Configuration;
using NameSorter.Interfaces;
using NameSorter.Services;

// Load configuration from appsettings.json
IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile(
        "appsettings.json",
        optional: false,
        reloadOnChange: false)
    .Build();

ApplicationOptions options =
    new ApplicationOptionsLoader(configuration).Load();
IFileService fileService = new FileService();
ISortingService sortingService = new SortingService();

// Create the application and run it
NameSorterApplication application =
    new NameSorterApplication(options, fileService, sortingService);

return new Main(application)
    .Run(args);