using Microsoft.Extensions.Configuration;

namespace NameSorter.Configuration
{
    public sealed class ApplicationOptionsLoader
    {
        private readonly IConfiguration configuration;

        public ApplicationOptionsLoader(IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);

            this.configuration = configuration;
        }

        /// <summary>
        /// Loads the application options from the configuration.
        /// </summary>
        /// <returns>The loaded application options.</returns>
        public ApplicationOptions Load()
        {
            return new ApplicationOptions
            {
                InputDirectory = GetRequiredValue(nameof(ApplicationOptions.InputDirectory)),
                WorkingDirectory = GetRequiredValue(nameof(ApplicationOptions.WorkingDirectory)),
                InputFileName = GetRequiredValue(nameof(ApplicationOptions.InputFileName)),
                OutputFileName = GetRequiredValue(nameof(ApplicationOptions.OutputFileName))
            };
        }

        /// <summary>
        /// Gets the value of the specified configuration key. Throws an exception if the value is null or whitespace.
        /// </summary>
        /// <param name="key">The configuration key.</param>
        /// <returns>The configuration value.</returns>
        /// <exception cref="InvalidOperationException">Exception thrown when the configuration value is null or whitespace.</exception>
        private string GetRequiredValue(string key)
        {
            string? value = configuration[key];

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"The '{key}' configuration setting is missing or empty.");
            }

            return value;
        }
    }
}
