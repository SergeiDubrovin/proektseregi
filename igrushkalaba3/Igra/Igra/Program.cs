using Igra;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Igra
{
    class Program
    {
        static List<Characters> characters = new List<Characters>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Меню ===");
                Console.WriteLine("1. Считать файл");
                Console.WriteLine("2. Вывести список объектов");
                Console.WriteLine("3. Выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ReadFile();
                        break;
                    case "2":
                        PrintList();
                        break;
                    case "3":
                        Console.WriteLine("Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
        }

        static void ReadFile()
        {
            Console.Write("Путь к файлу: ");
            string path = Console.ReadLine();

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }

            List<string> errors = new List<string>();
            characters = Characters.LoadFromFile(path, errors);

            foreach (string error in errors)
                Console.WriteLine(error);

            Console.WriteLine($"Загружено объектов: {characters.Count}");
        }

        static void PrintList()
        {
            if (characters.Count == 0)
            {
                Console.WriteLine("Список пуст. Сначала считайте файл.");
                return;
            }

            Console.WriteLine();
            for (int i = 0; i < characters.Count; i++)
            {
                Characters c = characters[i];
                Console.WriteLine($"{i + 1}. {c}");
                Console.WriteLine($"   Умение: {c.SpecialAbility()}");
            }
        }
    }
}