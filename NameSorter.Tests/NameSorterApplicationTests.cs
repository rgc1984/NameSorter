using NameSorter.Configuration;
using NameSorter.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NameSorter.Tests
{
    public class NameSorterApplicationTests
    {
        [Fact]
        public void Run_WithCustomInputPath_ReadsSortsAndWritesNames()
        {
            string temporaryDirectory = CreateTemporaryDirectory();

            try
            {
                string inputPath = Path.Combine(
                    temporaryDirectory,
                    "input.txt");

                ApplicationOptions options = new()
                {
                    InputDirectory = "Files/Input",
                    WorkingDirectory = temporaryDirectory,
                    InputFileName = "default.txt",
                    OutputFileName = "sorted.txt"
                };

                RecordingFileService fakeFileService = new()
                {
                    LinesToRead =
                    [
                        "John Smith",
                        "Alice Brown"
                    ]
                };

                RecordingSortingService fakeSortingService = new()
                {
                    SortedResult =
                    [
                        "Alice Brown",
                        "John Smith"
                    ]
                };

                NameSorterApplication application = new(
                    options,
                    fakeFileService,
                    fakeSortingService);

                SortingResult result = application.Run([inputPath]);

                Assert.Equal(
                    Path.GetFullPath(inputPath),
                    fakeFileService.ReadPath);

                Assert.Equal(
                    ["John Smith", "Alice Brown"],
                    fakeSortingService.ReceivedNames);

                Assert.Equal(
                    ["Alice Brown", "John Smith"],
                    fakeFileService.WrittenItems);

                Assert.Equal(
                    Path.Combine(
                        temporaryDirectory,
                        "sorted.txt"),
                    fakeFileService.WritePath);

                Assert.Equal(
                    ["Alice Brown", "John Smith"],
                    result.SortedNames);

                Assert.Equal(
                    fakeFileService.WritePath,
                    result.OutputFilePath);
            }
            finally
            {
                DeleteDirectory(temporaryDirectory);
            }
        }

        [Fact]
        public void Run_WithoutCustomInputPath_UsesConfiguredInputPath()
        {
            string temporaryDirectory = CreateTemporaryDirectory();

            try
            {
                ApplicationOptions options = new()
                {
                    InputDirectory = temporaryDirectory,
                    WorkingDirectory = temporaryDirectory,
                    InputFileName = "configured-input.txt",
                    OutputFileName = "sorted.txt"
                };

                RecordingFileService fakeFileService = new()
                {
                    LinesToRead = ["John Smith"]
                };

                RecordingSortingService fakeSortingService = new()
                {
                    SortedResult = ["John Smith"]
                };

                NameSorterApplication application = new(
                    options,
                    fakeFileService,
                    fakeSortingService);

                application.Run([]);

                string expectedInputPath = Path.Combine(
                    AppContext.BaseDirectory,
                    temporaryDirectory,
                    "configured-input.txt");

                Assert.Equal(
                    expectedInputPath,
                    fakeFileService.ReadPath);
            }
            finally
            {
                DeleteDirectory(temporaryDirectory);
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

        private static void DeleteDirectory(string directoryPath)
        {
            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(
                    directoryPath,
                    recursive: true);
            }
        }

        private sealed class RecordingFileService : IFileService
        {
            public IReadOnlyList<string> LinesToRead { get; init; } = [];

            public string? ReadPath { get; private set; }

            public string? WritePath { get; private set; }

            public IReadOnlyList<string>? WrittenItems { get; private set; }

            public IReadOnlyList<string> ConvertLinesToList(string filePath)
            {
                ReadPath = filePath;
                return LinesToRead;
            }

            public void WriteListToFile(
                string filePath,
                IReadOnlyList<string> items)
            {
                WritePath = filePath;
                WrittenItems = items;
            }
        }

        private sealed class RecordingSortingService : ISortingService
        {
            public IReadOnlyList<string> SortedResult { get; init; } = [];

            public IReadOnlyList<string>? ReceivedNames { get; private set; }

            public IReadOnlyList<string> SortNames(
                IReadOnlyList<string> names)
            {
                ReceivedNames = names;
                return SortedResult;
            }
        }
    }
}
