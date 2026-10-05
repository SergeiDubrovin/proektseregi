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
            Console.WriteLine("Введите данные в формате ГГГГ.ММ.ДД 'Название товара' кол-во (или просто нажмите Enter для выхода):");

            while (true)
            {
                Console.Write("\nСтрока: ");
                string input = Console.ReadLine();

                if (input == "")
                {
                    break;
                }

                ProductReceipt receipt = ProductReceipt.Parse(input);
                string text = receipt.ToString();
                Console.WriteLine($"Создан объект: {text}");
            }

            Console.WriteLine("Программа завершена.");
        }
    }
}