using System;
using System.Collections.Generic;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            LibraryCatalog catalog = new LibraryCatalog();

            // Add sample data
            catalog.AddItem(new Book("C# Programming", "John Doe", "2021", "Education"));
            catalog.AddItem(new Book("The Hobbit", "J.R.R. Tolkien", "1937", "Fantasy"));
            catalog.AddItem(new DVD("The Matrix", "Wachowski", "1999", 136));
            catalog.AddItem(new DVD("Inception", "Christopher Nolan", "2010", 148));

            bool running = true;
            while (running)
            {
                // 🔹 Hiển thị danh sách trước menu
                catalog.DisplayItems();

                Console.WriteLine("\n--- Library Menu ---");
                Console.WriteLine("1. Find Item");
                Console.WriteLine("2. Checkout Item");
                Console.WriteLine("3. Return Item");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        catalog.FindItem();
                        break;

                    case "2":
                        catalog.CheckoutItem();
                        break;

                    case "3":
                        catalog.ReturnItem();
                        break;

                    case "4":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option, try again.");
                        break;
                }
            }
        }
    }
}
