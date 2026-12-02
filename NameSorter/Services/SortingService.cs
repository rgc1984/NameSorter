using NameSorter.Interfaces;

namespace NameSorter.Services
{
    /// <summary>
    /// Sort helper class.
    /// </summary>
    public class SortingService : ISortingService
    {
        /// <inheritdoc />
        public IReadOnlyList<string> SortNames(IReadOnlyList<string> names)
        {
            if (names == null)
                throw new ArgumentNullException(nameof(names), "The list of names cannot be null.");

            //Validate names and split them into parts, storing the original name and its parts in a tuple
            List<(string Name, string[] Parts)> parsedNames = [];

            foreach (string? name in names)
            {
                parsedNames.Add(ParseAndValidateName(name));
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

        /// <summary>
        /// Parses and validates a name. 
        /// A name is considered valid if it is not null, empty, or whitespace and contains 
        /// at least one given name and one last name.
        /// </summary>
        /// <param name="name">Name to validate.</param>
        /// <returns>Full name and a string array of each of its parts.</returns>
        /// <exception cref="ArgumentException">Exception thrown when a name is not valid.</exception>
        private static (string Name, string[] Parts) ParseAndValidateName(
        string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Names cannot be empty.",
                    nameof(name));
            }

            string[] parts = name.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                throw new ArgumentException(
                    $"The name '{name}' must contain at least one given name and one last name.",
                    nameof(name));
            }

            return (name, parts);
        }
    }
}
