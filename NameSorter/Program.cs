using Microsoft.Extensions.Configuration;
using NameSorter.Helpers;
using System.Text.Json;

try
{
    //Get appsettings.json configuration
    IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

    string filePath;
    string workingDirectory = configuration["WorkingDirectory"]
        ?? throw new InvalidOperationException("The WorkingDirectory setting is missing.");
    string outputFileName = configuration["OutputFileName"]
        ?? throw new InvalidOperationException("The OutputFileName setting is missing.");

    // Check if a command-line argument is provided for the input file path
    if (args.Length > 0)
    {
        // Resolve the command-line path relative to the current working directory.
        filePath = Path.GetFullPath(args[0]);
    }
    else
    {
        string inputDirectory = configuration["InputDirectory"]
            ?? throw new InvalidOperationException("The InputDirectory setting is missing.");

        string inputFileName = configuration["InputFileName"]
            ?? throw new InvalidOperationException("The InputFileName setting is missing.");

        filePath = Path.Combine(
            AppContext.BaseDirectory,
            inputDirectory,
            inputFileName);
    }

    // Read names from the input file.
    List<string> names = FileHelper.ConvertLinesToList(filePath);

    //Sort names.
    var outputFilePath = Path.Combine(
        AppContext.BaseDirectory,
        workingDirectory,
        outputFileName);

    var sortedNames = SortHelper.SortNames(names);

    // Write the sorted names to the output file.
    FileHelper.WriteListToFile(
        outputFilePath,
        sortedNames);

    // Display the sorted names in the console.
    Console.WriteLine("Sorted names:");
    foreach (var name in sortedNames)
    {
        Console.WriteLine(name);
    }
    Console.WriteLine($"Sorted names written to {outputFilePath}.");
}
catch (FileNotFoundException exception)
{
    Console.Error.WriteLine($"File error: {exception.Message}");
}
catch (DirectoryNotFoundException exception)
{
    Console.Error.WriteLine($"Directory error: {exception.Message}");
}
catch (JsonException exception)
{
    Console.Error.WriteLine($"Configuration format error: {exception.Message}");
}
catch (InvalidOperationException exception)
{
    Console.Error.WriteLine($"Configuration error: {exception.Message}");
}
catch (IOException exception)
{
    Console.Error.WriteLine($"I/O error: {exception.Message}");
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Unexpected error: {exception.Message}");
}
