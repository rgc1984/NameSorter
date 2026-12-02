using System.Text.Json;

namespace NameSorter
{
    public sealed class Main
    {
        private readonly NameSorterApplication application;

        public Main(NameSorterApplication application)
        {
            ArgumentNullException.ThrowIfNull(application);

            this.application = application;
        }

        // Runs the application and returns an exit code.
        public int Run(string[] args)
        {
            try
            {
                SortingResult result = application.Run(args);

                Console.WriteLine("Sorted names:");

                foreach (string name in result.SortedNames)
                {
                    Console.WriteLine(name);
                }

                Console.WriteLine();
                Console.WriteLine(
                    $"Sorted names written to: {result.OutputFilePath}.");

                return 0;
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
                Console.Error.WriteLine(
                    $"Configuration format error: {exception.Message}");
            }
            catch (InvalidOperationException exception)
            {
                Console.Error.WriteLine(
                    $"Configuration error: {exception.Message}");
            }
            catch (IOException exception)
            {
                Console.Error.WriteLine($"I/O error: {exception.Message}");
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(
                    $"Unexpected error: {exception.Message}");
            }

            return 1;
        }
    }
}