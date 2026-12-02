namespace NameSorter.Configuration
{
    public sealed class ApplicationOptions
    {
        public string InputDirectory { get; init; } = string.Empty;
        public string WorkingDirectory { get; init; } = string.Empty;
        public string InputFileName { get; init; } = string.Empty;
        public string OutputFileName { get; init; } = string.Empty;
    }
}
