namespace NameSorter.Helpers
{
    /// <summary>
    /// File helper class.
    /// </summary>
    public static class FileHelper
    {
        /// <summary>
        /// Converts lines of a file to a list of strings.
        /// </summary>
        /// <param name="filePath">Path and name of file (e.g. C:/file.txt)</param>
        /// <returns>List of strings containing the lines of the file.</returns>
        /// <exception cref="ArgumentException">Exception thrown when the file path is empty.</exception>
        /// <exception cref="FileNotFoundException">Exception thrown when the specified file is not found.</exception>
        public static List<string> ConvertLinesToList(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified file was not found.", filePath);

            return File.ReadLines(filePath).ToList();
        }

        /// <summary>
        /// Writes string items from a list to a file. If the directory path does not exist, it will be created.
        /// </summary>
        /// <param name="filePath">Path and name of file (e.g. C:/file.txt)</param>
        /// <param name="items">List of strings contaiining items to write.</param>
        /// <exception cref="ArgumentException">Exception thrown when file path is empty.</exception>
        /// <exception cref="ArgumentNullException">Exception thrown when list of items is null.</exception>
        public static void WriteListToFile(string filePath, List<string> items)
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
