using Xunit;

namespace Pis1laba.Tests
{
    public class WarehouseTests
    {
        [Fact]
        public void Constructor_SetsFields_OccupiedIsZero()
        {
            var w = new Warehouse("Главный", "Ленина 1", 100);
            Assert.Equal("Главный", w.Name);
            Assert.Equal("Ленина 1", w.Address);
            Assert.Equal(100, w.Capacity);
            Assert.Equal(0, w.Occupied);
        }

        [Fact]
        public void FreeSpace_InitiallyEqualsCapacity()
        {
            var w = new Warehouse("Главный", "Ленина 1", 100);
            Assert.Equal(100, w.FreeSpace);
        }

        [Fact]
        public void TryStore_True_IncreasesOccupied()
        {
            var w = new Warehouse("Главный", "Ленина 1", 100);
            Assert.True(w.TryStore(30));
            Assert.Equal(30, w.Occupied);
            Assert.Equal(70, w.FreeSpace);
        }

        [Fact]
        public void TryStore_False_WhenNotEnoughSpace_AndOccupiedUnchanged()
        {
            var w = new Warehouse("Главный", "Ленина 1", 100);
            w.TryStore(80);
            Assert.False(w.TryStore(30));
            Assert.Equal(80, w.Occupied);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void TryStore_False_WhenQuantityNotPositive(int qty)
        {
            var w = new Warehouse("Главный", "Ленина 1", 100);
            Assert.False(w.TryStore(qty));
            Assert.Equal(0, w.Occupied);
        }

        [Fact]
        public void GetInfo_ContainsOccupancy()
        {
            var w = new Warehouse("Главный", "Ленина 1", 100);
            w.TryStore(30);
            var info = w.GetInfo();
            Assert.Contains("Главный", info);
            Assert.Contains("30/100", info);
            Assert.Contains("свободно 70", info);
        }
    }
}