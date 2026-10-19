//using System;
//using System.Collections.Generic;

//namespace Pis1laba
//{
//    internal class Program
//    {
//        private static void Main(string[] args)
//        {
//            List<ProductReceipt> receiptsList = new List<ProductReceipt>();
//            List<StockItem> stockItems = new List<StockItem>();

//            Console.WriteLine("Формат ввода (10 полей через ';'):");
//            Console.WriteLine("дата;товар;кол-во;цена;поставщик;страна;рейтинг;склад;адрес;вместимость");
//            Console.WriteLine("Пример:");
//            Console.WriteLine("2024.05.10;Молоко;100;59.90;Молочный мир;Россия;8;Главный склад;ул. Ленина 1;5000");

//            while (true)
//            {
//                Console.WriteLine("\n=== МЕНЮ ===");
//                Console.WriteLine("1. Добавить объект");
//                Console.WriteLine("2. Вывести список поступлений");
//                Console.WriteLine("3. Показать все объекты склада (полиморфный вызов)");
//                Console.WriteLine("4. Разместить товар на складе");
//                Console.WriteLine("5. Прервать программу");
//                Console.Write("Выберите пункт (1-5): ");

//                string choice = Console.ReadLine();

//                if (choice == "1")
//                {
//                    Console.Write("\nВвод: ");
//                    string input = Console.ReadLine();

//                    try
//                    {
//                        ProductReceipt item = ProductReceipt.Parse(input);
//                        receiptsList.Add(item);
//                        stockItems.Add(item.Supplier);
//                        stockItems.Add(item.Warehouse);
//                        Console.WriteLine("Успешно добавлено!");
//                    }
//                    catch (Exception ex)
//                    {
//                        Console.WriteLine($"Ошибка разбора: {ex.Message}");
//                    }
//                }
//                else if (choice == "2")
//                {
//                    Console.WriteLine("\n=== СПИСОК ПОСТУПЛЕНИЙ ===");

//                    if (receiptsList.Count == 0)
//                    {
//                        Console.WriteLine("Список пуст.");
//                    }
//                    else
//                    {
//                        for (int i = 0; i < receiptsList.Count; i++)
//                        {
//                            Console.WriteLine($"{i + 1}. {receiptsList[i]}");
//                        }
//                    }
//                }
//                else if (choice == "3")
//                {
//                    Console.WriteLine("\n=== ВСЕ ОБЪЕКТЫ СКЛАДА (полиморфный вызов) ===");

//                    if (stockItems.Count == 0)
//                    {
//                        Console.WriteLine("Пусто.");
//                    }
//                    else
//                    {
//                        foreach (StockItem item in stockItems)
//                        {
//                            Console.WriteLine(item.GetInfo());
//                        }
//                    }
//                }
//                else if (choice == "4")
//                {
//                    Console.Write("\nНомер поступления: ");
//                    if (int.TryParse(Console.ReadLine(), out int idx) &&
//                        idx >= 1 && idx <= receiptsList.Count)
//                    {
//                        ProductReceipt r = receiptsList[idx - 1];
//                        Warehouse w = r.Warehouse as Warehouse;
//                        if (w == null)
//                        {
//                            Console.WriteLine("Склад не найден.");
//                        }
//                        else if (w.TryStore(r.Quantity))
//                        {
//                            Console.WriteLine($"Размещено. Свободно: {w.FreeSpace}");
//                        }
//                        else
//                        {
//                            Console.WriteLine("Недостаточно места!");
//                        }
//                    }
//                    else
//                    {
//                        Console.WriteLine("Неверный номер.");
//                    }
//                }
//                else if (choice == "5")
//                {
//                    Console.WriteLine("\nПрограмма завершена.");
//                    break;
//                }
//                else
//                {
//                    Console.WriteLine("Неверный ввод! Введите 1-5.");
//                }
//            }
//        }
//    }
//}