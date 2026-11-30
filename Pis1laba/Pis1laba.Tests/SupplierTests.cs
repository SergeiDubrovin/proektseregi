using Xunit;

namespace Pis1laba.Tests
{
    public class SupplierTests
    {
        [Fact]
        public void Constructor_SetsAllFields()
        {
            var s = new Supplier("Ромашка", "Россия", "+7-999", 8);
            Assert.Equal("Ромашка", s.Name);
            Assert.Equal("Россия", s.Country);
            Assert.Equal("+7-999", s.ContactPhone);
            Assert.Equal(8, s.Rating);
        }

        [Theory]
        [InlineData(10, true)]
        [InlineData(8, true)]
        [InlineData(7, true)]
        [InlineData(6, false)]
        [InlineData(1, false)]
        [InlineData(0, false)]
        public void IsReliable_ReturnsExpected(int rating, bool expected)
        {
            var s = new Supplier("X", "Y", "Z", rating);
            Assert.Equal(expected, s.IsReliable());
        }

        [Fact]
        public void GetInfo_ContainsNameCountryRating()
        {
            var s = new Supplier("Ромашка", "Россия", "+7", 9);
            var info = s.GetInfo();
            Assert.Contains("Ромашка", info);
            Assert.Contains("Россия", info);
            Assert.Contains("9/10", info);
        }
    }
}