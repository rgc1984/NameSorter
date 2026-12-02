using NameSorter.Interfaces;
using NameSorter.Services;

namespace NameSorter.Tests
{
    public class FileHelperTests
    {
        private readonly IFileService fileService = new FileService();

        [Fact]
        public void ConvertLinesToList_ReturnsAllFileLines()
        {
            string directoryPath = CreateTemporaryDirectory();
            string filePath = Path.Combine(directoryPath, "names.txt");

            try
            {
                File.WriteAllLines(
                    filePath,
                    ["John Smith", "Alice Brown"]);

                var result = fileService.ConvertLinesToList(filePath);

                Assert.Equal(
                    ["John Smith", "Alice Brown"],
                    result);
            }
            finally
            {
                Directory.Delete(directoryPath, recursive: true);
            }
        }

        [Fact]
        public void ConvertLinesToList_ThrowsWhenFileDoesNotExist()
        {
            string filePath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString(),
                "missing.txt");

            Assert.Throws<FileNotFoundException>(
                () => fileService.ConvertLinesToList(filePath));
        }

        [Fact]
        public void WriteListToFile_CreatesDirectoryAndWritesLines()
        {
            string directoryPath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

            string filePath = Path.Combine(
                directoryPath,
                "output.txt");

            try
            {
                List<string> names =
                [
                    "Alice Brown",
                    "John Smith"
                ];

                fileService.WriteListToFile(filePath, names);

                Assert.True(File.Exists(filePath));
                Assert.Equal(names, File.ReadAllLines(filePath));
            }
            finally
            {
                Directory.Delete(directoryPath, recursive: true);
            }
        }

        private static string CreateTemporaryDirectory()
        {
            string directoryPath = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(directoryPath);

            return directoryPath;
        }
    }
}