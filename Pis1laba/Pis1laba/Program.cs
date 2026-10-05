using System;

namespace Pis1laba
{
    public class ProductReceipt
    {
        public DateTime Date { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }

        public ProductReceipt(DateTime date, string productName, int quantity)
        {
            Date = date;
            ProductName = productName;
            Quantity = quantity;
        }

        public static ProductReceipt Parse(string input)
        {
            int firstQuote = input.IndexOf('"');
            int lastQuote = input.LastIndexOf('"');

            string datePart = input.Substring(0, firstQuote).Trim();
            string namePart = input.Substring(firstQuote + 1, lastQuote - firstQuote - 1);
            string quantityPart = input.Substring(lastQuote + 1).Trim();

            DateTime date = DateTime.Parse(datePart);
            string productName = namePart;
            int quantity = int.Parse(quantityPart);

            return new ProductReceipt(date, productName, quantity);
        }

        public override string ToString()
        {
            return $"Дата: {Date:yyyy.MM.dd} | Товар: \"{ProductName}\" | Количество: {Quantity} шт.";
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            List<ProductReceipt> receiptsList = new List<ProductReceipt>();
            Console.WriteLine("Введите данные в формате ГГГГ.ММ.ДД 'Название товара' кол-во (или просто нажмите Enter для выхода):");

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Добавить объект");
                Console.WriteLine("2. Вывести список объектов");
                Console.WriteLine("3. Прервать программу");
                Console.Write("Выберите пункт (1-3): ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("\nВведите строку вида: гггг.мм.дд \"Название\" количество");
                    Console.Write("Ввод: ");
                    string input = Console.ReadLine();

                    ProductReceipt item = ProductReceipt.Parse(input);
                    receiptsList.Add(item);

                    Console.WriteLine("Успешно добавлено!");
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\n=== СПИСОК ДОБАВЛЕННЫХ ОБЪЕКТОВ ===");

                    if (receiptsList.Count == 0)
                    {
                        Console.WriteLine("Список пока пуст.");
                    }
                    else
                    {
                        for (int i = 0; i < receiptsList.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {receiptsList[i].ToString()}");
                        }
                    }
                    Console.Write("\nСтрока: ");
                }
                else if (choice == "3")
                {
                    Console.WriteLine("\nПрограмма завершена.");
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный ввод! Введите 1,2 или 3.");
                }
            }
        }
    }
}