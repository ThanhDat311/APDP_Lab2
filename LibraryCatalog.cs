using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab2
{
    public class LibraryCatalog
    {
        private List<LibraryItem> items;

        public LibraryCatalog()
        {
            items = new List<LibraryItem>();
        }

        public void AddItem(LibraryItem item)
        {
            items.Add(item);
        }

        public void DisplayItems()
        {
            Console.WriteLine("\n--- Library Catalog ---");

            var query = items.Select(item =>
                $"{item.GetType().Name}: {item.Title} by {item.Author} ({item.PublicationDate}) - Available: {item.Available}");

            foreach (var line in query)
            {
                Console.WriteLine(line);
            }
        }

        public void FindItem()
        {
            Console.Write("Enter title or author keyword: ");
            string keyword = Console.ReadLine();

            // LINQ query t?m theo Title ho?c Author
            var foundItems = items
                .Where(item =>
                       (item.Title != null && item.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                       (item.Author != null && item.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (foundItems.Any())
            {
                Console.WriteLine($"\nFound {foundItems.Count} item(s):");
                foreach (var item in foundItems)
                {
                    Console.WriteLine($"{item.GetType().Name}: {item.Title} by {item.Author} ({item.PublicationDate}) - Available: {item.Available}");
                }
            }
            else
            {
                Console.WriteLine("No item found.");
            }
        }

        public void CheckoutItem()
        {
            Console.Write("Enter title to checkout: ");
            string title = Console.ReadLine();

            var item = items.FirstOrDefault(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (item != null) item.Checkout();
            else Console.WriteLine("Item not found.");
        }

        public void ReturnItem()
        {
            Console.Write("Enter title to return: ");
            string title = Console.ReadLine();

            var item = items.FirstOrDefault(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (item != null) item.ReturnItem();
            else Console.WriteLine("Item not found.");
        }
    }
}
