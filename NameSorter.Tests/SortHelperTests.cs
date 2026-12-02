using NameSorter.Helpers;

namespace NameSorter.Tests
{
    public class SortHelperTests
    {
        [Fact]
        public void SortNames_SortsByLastNameThenGivenName()
        {
            List<string> names =
            [
                "John Paul Jaid Smith",
                "Alice Marie Brown",                
                "Bob Smith",
                "Alice Roberts",
                "James Francis Herwig",
                "John Paul Thomas Smith",
                "John Paul Smith",
            ];

            List<string> result = SortHelper.SortNames(names);

            Assert.Equal(
                [
                    "Alice Marie Brown", 
                    "James Francis Herwig", 
                    "Alice Roberts", 
                    "Bob Smith",
                    "John Paul Smith",
                    "John Paul Jaid Smith",
                    "John Paul Thomas Smith"
                ],
                result);
        }

        [Fact]
        public void SortNames_SortsWhenGivenNamesAreEqual()
        {
            List<string> names =
            [
                "John Paul Smith",
                "John Paul Twist",
                "John Paul Anderson"                
            ];

            List<string> result = SortHelper.SortNames(names);

            Assert.Equal(
                ["John Paul Anderson", "John Paul Smith", "John Paul Twist"],
                result);
        }

        [Fact]
        public void SortNames_ThrowsWhenNameHasNoGivenName()
        {
            List<string> names =
            [
                "Smith"
            ];

            ArgumentException exception = Assert.Throws<ArgumentException>(
                () => SortHelper.SortNames(names));

            Assert.Contains(
                "at least one given name and one surname",
                exception.Message);
        }

        [Fact]
        public void SortNames_ThrowsWhenNameIsEmpty()
        {
            List<string> names =
            [
                "John Smith",
                "",
                "Bob Smith"
            ];

            Assert.Throws<ArgumentException>(
                () => SortHelper.SortNames(names));
        }

        [Fact]
        public void SortNames_ThrowsWhenNamesIsNull()
        {
            Assert.Throws<ArgumentNullException>(
                () => SortHelper.SortNames(null!));
        }

        [Fact]
        public void SortNames_ThrowsWhenNamesContainsNull()
        {
            List<string> names =
            [
                "John Smith",
                "Alice Brown",
                null!
            ];

            Assert.Throws<ArgumentException>(
                () => SortHelper.SortNames(names));
        }
    }
}
