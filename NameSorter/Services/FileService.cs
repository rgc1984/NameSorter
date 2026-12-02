using NameSorter.Interfaces;

namespace NameSorter.Services
{
    /// <summary>
    /// File service class.
    /// </summary>
    public class FileService : IFileService
    {
        /// <inheritdoc />
        public IReadOnlyList<string> ConvertLinesToList(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified file was not found.", filePath);

            return File.ReadLines(filePath).ToList();
        }

        /// <inheritdoc />
        public void WriteListToFile(string filePath, IReadOnlyList<string> items)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            if (items == null)
                throw new ArgumentNullException(nameof(items), "The list of items cannot be null.");

            string? directoryPath = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrWhiteSpace(directoryPath))
                Directory.CreateDirectory(directoryPath);

            File.WriteAllLines(filePath, items);
        }
    }
}
