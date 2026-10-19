using System;
using System.Collections.Generic;

namespace Pis1laba
{
    public class Menu
    {
        private List<MenuItem> items = new List<MenuItem>();

        public void Add(string title, Action action)
        {
            items.Add(new MenuItem(title, action));
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                for (int i = 0; i < items.Count; i++)
                    Console.WriteLine($"{i + 1}. {items[i].Title}");
                Console.WriteLine($"{items.Count + 1}. Выход");

                int choice = int.Parse(Console.ReadLine());

                if (choice == items.Count + 1)
                {
                    Console.WriteLine("Пока!");
                    return;
                }

                items[choice - 1].Run();
            }
        }
    }
}