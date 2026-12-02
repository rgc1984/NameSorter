namespace NameSorter.Interfaces
{
    /// <summary>
    /// File service interface.
    /// </summary>
    public interface IFileService
    {
        /// <summary>
        /// Converts lines of a file to a list of strings.
        /// </summary>
        /// <param name="filePath">Path and name of file (e.g. C:/file.txt)</param>
        /// <returns>List of strings containing the lines of the file.</returns>
        /// <exception cref="ArgumentException">Exception thrown when the file path is empty.</exception>
        /// <exception cref="FileNotFoundException">Exception thrown when the specified file is not found.</exception>
        IReadOnlyList<string> ConvertLinesToList(string filePath);

        /// <summary>
        /// Writes string items from a list to a file. If the directory path does not exist, it will be created.
        /// </summary>
        /// <param name="filePath">Path and name of file (e.g. C:/file.txt)</param>
        /// <param name="items">List of strings contaiining items to write.</param>
        /// <exception cref="ArgumentException">Exception thrown when file path is empty.</exception>
        /// <exception cref="ArgumentNullException">Exception thrown when list of items is null.</exception>
        void WriteListToFile(string filePath, IReadOnlyList<string> items);
    }
}
