using System;
using System.Collections.Generic;
using System.Text;

namespace oopTask
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public bool IsBorrowed { get; set; }

        public Book(int id, string title, string author, double price)
        {
            Id = id;
            Title = title;
            Author = author;
            Price = price;
            IsBorrowed = false; 
        }
        public void Display()
        {
            Console.WriteLine("************* Book *************");
            Console.WriteLine($"Book title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Price: {Price}$");
            Console.WriteLine("********************************");

        }
    }
}
