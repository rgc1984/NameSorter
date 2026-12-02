namespace NameSorter.Interfaces
{
    /// <summary>
    /// Sorting service interface.
    /// </summary>
    public interface ISortingService
    {
        /// <summary>
        /// Sorts names from a list. Names are sorted by last name, then by given names.
        /// </summary>
        /// <param name="names">List of strings with unsorted names.</param>
        /// <returns>List of strings with sorted names.</returns>
        /// <exception cref="ArgumentNullException">Exception thrown when the list of names is null.</exception>
        IReadOnlyList<string> SortNames(IReadOnlyList<string> names);
    }
}
