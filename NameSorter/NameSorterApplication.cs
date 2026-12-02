using NameSorter.Configuration;
using NameSorter.Interfaces;

namespace NameSorter
{
    public sealed class NameSorterApplication
    {
        private readonly ApplicationOptions _options;
        private readonly IFileService _fileService;
        private readonly ISortingService _sortingService;

        public NameSorterApplication(ApplicationOptions options, IFileService fileService, ISortingService sortingService)
        {
            _options = options;
            _fileService = fileService;
            _sortingService = sortingService;
        }

        /// <summary>
        /// Runs the NameSorter application with the specified command-line arguments.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        /// <returns>Sorting result.</returns>
        public SortingResult Run(string[] args)
        {
            string inputFilePath = ResolveInputFilePath(args, _options);

            // Read names from the input file, sort them, and write to the output file
            IReadOnlyList<string> names =
                _fileService.ConvertLinesToList(inputFilePath);

            // Sort the names using the sorting service
            IReadOnlyList<string> sortedNames =
                _sortingService.SortNames(names);

            string outputFilePath = Path.Combine(
                AppContext.BaseDirectory,
                _options.WorkingDirectory,
                _options.OutputFileName);

            // Write the sorted names to the output file
            _fileService.WriteListToFile(
                outputFilePath,
                sortedNames);

            return new SortingResult(
                outputFilePath,
                sortedNames);
        }

        /// <summary>
        /// Resolves the input file path based on command-line arguments or application options.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        /// <param name="options">Application options.</param>
        /// <returns>The resolved input file path.</returns>
        private static string ResolveInputFilePath(
            string[] args,
            ApplicationOptions options)
        {
            if (args.Length > 0)
            {
                return Path.GetFullPath(args[0]);
            }

            return Path.Combine(
                AppContext.BaseDirectory,
                options.InputDirectory,
                options.InputFileName);
        }
    }

    /// <summary>
    /// SortingResult represents the result of the sorting operation, including the output file path and the sorted names.  
    /// </summary>
    /// <param name="OutputFilePath">The path to the output file.</param>
    /// <param name="SortedNames">The list of sorted names.</param>
    public sealed record SortingResult(
        string OutputFilePath,
        IReadOnlyList<string> SortedNames);
}