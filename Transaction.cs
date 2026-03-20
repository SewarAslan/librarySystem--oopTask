using System;
using System.Collections.Generic;
using System.Text;

namespace oopTask
{
    internal class Transaction
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }

        public Transaction(int id, string bookTitle, string memberName, DateTime date, TransactionType type)
        {
            Id = id;
            BookTitle = bookTitle;
            MemberName = memberName;
            Date = date;
            Type = type;
        }

        public void Display()
        {
            Console.WriteLine("----------- Transaction -----------");
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Book Title: {BookTitle}");
            Console.WriteLine($"Member Name: {MemberName}");
            Console.WriteLine($"Date: {Date}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine("-----------------------------------");
        }
    }

}
