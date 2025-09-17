using System;

namespace Lab2
{
    public class DVD : LibraryItem
    {
        public int Runtime { get; set; } // minutes

        public DVD(string title, string author, string publicationDate, int runtime)
            : base(title, author, publicationDate)
        {
            Runtime = runtime;
        }

        public override void Checkout()
        {
            if (Available)
            {
                Available = false;
                Console.WriteLine($"DVD '{Title}' checked out successfully.");
            }
            else
            {
                Console.WriteLine($"DVD '{Title}' is not available.");
            }
        }

        public override void ReturnItem()
        {
            if (!Available)
            {
                Available = true;
                Console.WriteLine($"DVD '{Title}' returned.");
            }
            else
            {
                Console.WriteLine($"DVD '{Title}' was not checked out.");
            }
        }
    }
}
