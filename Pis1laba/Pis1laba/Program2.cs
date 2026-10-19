using System;
using System.Collections.Generic;

namespace Pis1laba
{
    internal class Program2
    {
        static List<ProductReceipt> receipts = new List<ProductReceipt>();
        static List<StockItem> stockItems = new List<StockItem>();

        private static void Main()
        {
            Console.WriteLine("Формат ввода (10 полей через ';'):");
            Console.WriteLine("дата;товар;кол-во;цена;поставщик;страна;рейтинг;склад;адрес;вместимость");
            Console.WriteLine("Пример:");
            Console.WriteLine("2024.05.10;Молоко;100;59.90;Молочный мир;Россия;8;Главный склад;ул. Ленина 1;5000");
            Menu menu = new Menu();
            menu.Add("Добавить объект", AddReceipt);
            menu.Add("Список поступлений", ShowReceipts);
            menu.Add("Объекты склада", ShowStockItems);
            menu.Add("Разместить на складе", StoreOnWarehouse);

            menu.Run();
        }

        static void AddReceipt()
        {
            Console.Write("Ввод: ");
            string input = Console.ReadLine();

            ProductReceipt item = ProductReceipt.Parse(input);
            receipts.Add(item);
            stockItems.Add(item.Supplier);
            stockItems.Add(item.Warehouse);

            Console.WriteLine("Добавлено.");
        }

        static void ShowReceipts()
        {
            foreach (ProductReceipt r in receipts)
                Console.WriteLine(r);
        }

        static void ShowStockItems()
        {
            foreach (StockItem s in stockItems)
                Console.WriteLine(s.GetInfo());
        }

        static void StoreOnWarehouse()
        {
            Console.Write("Номер поступления: ");
            int n = int.Parse(Console.ReadLine());

            ProductReceipt r = receipts[n - 1];
            Warehouse w = (Warehouse)r.Warehouse;

            if (w.TryStore(r.Quantity))
                Console.WriteLine($"Размещено. Свободно: {w.FreeSpace}");
            else
                Console.WriteLine("Недостаточно места!");
        }
    }
}