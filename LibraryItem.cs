using System;

namespace Lab2
{
    public abstract class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string PublicationDate { get; set; }
        public bool Available { get; set; }

        public LibraryItem(string title, string author, string publicationDate)
        {
            Title = title;
            Author = author;
            PublicationDate = publicationDate;
            Available = true; // m?c ð?nh item có s?n
        }

        // Abstract methods
        public abstract void Checkout();
        public abstract void ReturnItem();
    }
}
