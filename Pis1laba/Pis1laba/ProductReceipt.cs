using System;
using System.Globalization;

namespace Pis1laba
{
    public class ProductReceipt
    {
        public DateTime Date { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public StockItem Supplier { get; set; }
        public StockItem Warehouse { get; set; }

        public ProductReceipt(DateTime date, string productName, int quantity,
                              decimal unitPrice, StockItem supplier, StockItem warehouse)
        {
            Date = date;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            Supplier = supplier;
            Warehouse = warehouse;
        }

        public decimal TotalCost
        {
            get { return Quantity * UnitPrice; }
        }

        public static ProductReceipt Parse(string input)
        {
            // Формат: дата;товар;кол-во;цена;поставщик;страна;рейтинг;склад;адрес;вместимость
            var parts = input.Split(';');
            if (parts.Length != 10)
                throw new FormatException(
                    "Ожидается 10 полей, разделённых ';'. " +
                    "Пример: 2024.05.10;Молоко;100;59.90;Молочный мир;Россия;8;Главный склад;ул. Ленина 1;5000");

            DateTime date = DateTime.ParseExact(
                parts[0].Trim(), "yyyy.MM.dd", CultureInfo.InvariantCulture);

            string productName = parts[1].Trim();
            int quantity = int.Parse(parts[2].Trim());
            decimal unitPrice = decimal.Parse(parts[3].Trim(), CultureInfo.InvariantCulture);

            Supplier supplier = new Supplier(
                parts[4].Trim(),
                parts[5].Trim(),
                "—",
                int.Parse(parts[6].Trim()));

            Warehouse warehouse = new Warehouse(
                parts[7].Trim(),
                parts[8].Trim(),
                int.Parse(parts[9].Trim()));

            return new ProductReceipt(date, productName, quantity, unitPrice, supplier, warehouse);
        }

        public override string ToString()
        {
            return $"Дата: {Date:yyyy.MM.dd} | Товар: \"{ProductName}\" | " +
                   $"Кол-во: {Quantity} шт. | Цена: {UnitPrice:F2} | Сумма: {TotalCost:F2} | " +
                   $"Поставщик: {Supplier.Name} | Склад: {Warehouse.Name}";
        }
    }
}