using System;
using Xunit;

namespace Pis1laba.Tests
{
    public class ProductReceiptTests
    {
        private const string Valid =
            "2024.05.10;Молоко;100;59.90;Молочный мир;Россия;8;Главный склад;ул. Ленина 1;5000";

        [Fact]
        public void Parse_ReturnsCorrectFields()
        {
            var r = ProductReceipt.Parse(Valid);
            Assert.Equal(new DateTime(2024, 5, 10), r.Date);
            Assert.Equal("Молоко", r.ProductName);
            Assert.Equal(100, r.Quantity);
            Assert.Equal(59.90m, r.UnitPrice);
            Assert.Equal("Молочный мир", r.Supplier.Name);
            Assert.Equal("Главный склад", r.Warehouse.Name);
        }

        [Fact]
        public void Parse_SupplierAndWarehouse_AreCorrectTypes()
        {
            var r = ProductReceipt.Parse(Valid);
            Assert.IsType<Supplier>(r.Supplier);
            Assert.IsType<Warehouse>(r.Warehouse);
        }

        [Fact]
        public void Parse_SupplierIsPolymorphicStockItem()
        {
            var r = ProductReceipt.Parse(Valid);
            Assert.IsAssignableFrom<StockItem>(r.Supplier);
            Assert.IsAssignableFrom<StockItem>(r.Warehouse);
        }

        [Fact]
        public void Parse_Throws_WhenWrongFieldCount()
        {
            Assert.Throws<FormatException>(() => ProductReceipt.Parse("a;b;c"));
        }

        [Fact]
        public void Parse_Throws_WhenDateInvalid()
        {
            var bad = "not-a-date;Молоко;1;1;X;Y;1;Z;W;1";
            Assert.ThrowsAny<Exception>(() => ProductReceipt.Parse(bad));
        }

        [Fact]
        public void TotalCost_IsQuantityTimesPrice()
        {
            var r = ProductReceipt.Parse(Valid);
            Assert.Equal(5990m, r.TotalCost);
        }

        [Fact]
        public void ToString_ContainsProductName()
        {
            var r = ProductReceipt.Parse(Valid);
            Assert.Contains("Молоко", r.ToString());
            Assert.Contains("Молочный мир", r.ToString());
        }
    }
}