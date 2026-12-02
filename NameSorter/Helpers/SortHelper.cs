namespace NameSorter.Helpers
{
    /// <summary>
    /// Sort helper class.
    /// </summary>
    public static class SortHelper
    {
        /// <summary>
        /// Sorts names from a list. Names are sorted by last name, then by given names.
        /// </summary>
        /// <param name="names">List of strings with unsorted names.</param>
        /// <returns>List of strings with sorted names.</returns>
        /// <exception cref="ArgumentNullException">Exception thrown when the list of names is null.</exception>
        public static List<string> SortNames(List<string> names)
        {
            if (names == null)
                throw new ArgumentNullException(nameof(names), "The list of names cannot be null.");

            //Validate names and split them into parts, storing the original name and its parts in a tuple
            List<(string Name, string[] Parts)> parsedNames = [];

            foreach (string? name in names)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException(
                        "Names cannot be empty.",
                        nameof(names));
                }

                string[] parts = name.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 2)
                {
                    throw new ArgumentException(
                        $"The name '{name}' must contain at least one given name and one surname.",
                        nameof(names));
                }

                parsedNames.Add((name, parts));
            }

            return parsedNames
                .OrderBy(
                    item => item.Parts[^1],
                    StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(
                    item => string.Join(" ", item.Parts[..^1]),
                    StringComparer.CurrentCultureIgnoreCase)
                .Select(item => item.Name)
                .ToList();
        }
    }
}
