using System;
using System.Collections.Generic;
using System.Text;

namespace oopTask
{
    internal abstract class Member : IFineCalculator
    {
        #region member fields
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public Book[] BorrowedBooks { get; set; }
        public int BorrowIndex { get; set; }

        #endregion
        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
            BorrowIndex = 0;
        }
         public void DisplayMember()
        {
            Console.WriteLine("=========== Member ===========");
            Console.WriteLine($"Member name: {Name}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine("==============================");

        }
        public  bool BorrowBook(Book book)
        {
            if (BorrowIndex < GetMaxBorrowLimit())
            {
                BorrowedBooks[BorrowIndex] = book;
                BorrowIndex++;
                book.IsBorrowed = true;
                Console.WriteLine($"Book '{book.Title}' borrowed successfully by {Name}.");
                return true;
            }
            else
            {
                Console.WriteLine($"Sorry, {Name} has reached the maximum borrow limit of {GetMaxBorrowLimit()} books.");
                return false;
            }

        }

        public  bool ReturnBook(Book book)
        {
            for (int i = 0; i < BorrowIndex; i++)
            {
                if (BorrowedBooks[i] != null && BorrowedBooks[i].Id == book.Id)
                {
                    BorrowedBooks[i].IsBorrowed = false;
                    Console.WriteLine($"Book '{book.Title}' returned successfully by {Name}.");

                    for (int j = i; j < BorrowIndex - 1; j++)
                    {
                        BorrowedBooks[j] = BorrowedBooks[j + 1];
                    }
                    BorrowedBooks[BorrowIndex - 1] = null;
                    BorrowIndex--;
                    return true;
                }
            }
            Console.WriteLine($"Sorry, {Name} did not borrow the book '{book.Title}'.");
            return false;
        }
        public abstract int GetMaxBorrowLimit();

        public double CalculateFine(int daysLate)
        {
            return daysLate * 0.1;
        }

        public static bool operator >(Member m1, Member m2)
        {
            return m1.BorrowIndex > m2.BorrowIndex;
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.BorrowIndex < m2.BorrowIndex;
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.BorrowIndex + m2.BorrowIndex;
        }
    }
}
