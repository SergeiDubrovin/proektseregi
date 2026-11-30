using Xunit;

namespace Pis1laba.Tests
{
    public class StockItemTests
    {
        private class TestItem : StockItem
        {
            public TestItem(string name) : base(name) { }
        }

        [Fact]
        public void Constructor_SetsName()
        {
            var item = new TestItem("Тест");
            Assert.Equal("Тест", item.Name);
        }

        [Fact]
        public void GetInfo_ReturnsDefaultFormat()
        {
            var item = new TestItem("Тест");
            Assert.Equal("Объект склада: Тест", item.GetInfo());
        }

        [Fact]
        public void ToString_EqualsGetInfo()
        {
            var item = new TestItem("Тест");
            Assert.Equal(item.GetInfo(), item.ToString());
        }

        [Fact]
        public void GetInfo_IsVirtual_OverriddenBySupplier()
        {
            StockItem item = new Supplier("X", "Y", "Z", 5);
            Assert.StartsWith("Поставщик:", item.GetInfo());
        }

        [Fact]
        public void GetInfo_IsVirtual_OverriddenByWarehouse()
        {
            StockItem item = new Warehouse("X", "Y", 10);
            Assert.StartsWith("Склад:", item.GetInfo());
        }
    }
}