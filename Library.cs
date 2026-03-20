using System;
using System.Collections.Generic;
using System.Text;

namespace oopTask
{
    internal class Library
    {
        public Book[] Books;
        public Member[] Members;
        public Transaction[] Transactions;
        public static int TotalBorrowedBooks = 0;
        private int bookIndex = 0;
        private int memberIndex = 0;
        private int transactionIndex = 0;
        public Library(int booksSize, int membersSize, int transactionsSize)
        {
            Books = new Book[booksSize];
            Members = new Member[membersSize];
            Transactions = new Transaction[transactionsSize];
        }
        public void AddBook(Book book)
        {
            if (bookIndex < Books.Length)
            {
                Books[bookIndex] = book;
                bookIndex++;
                Console.WriteLine($"Book '{book.Title}' added successfully.");
            }
            else
            {
                Console.WriteLine("Sorry, the library is full. Cannot add more books.");
            }
        }
        public void AddMember(Member member)
        {
            if (memberIndex < Members.Length)
            {
                Members[memberIndex] = member;
                memberIndex++;
                Console.WriteLine($"Member '{member.Name}' added successfully.");
            }
            else
            {
                Console.WriteLine("Sorry, the library is full. Cannot add more members.");
            }
        }
        public void BorrowBook(int memberId, int bookId)
        {
            Member member = null;
            Book book = null;

            for (int i = 0; i < memberIndex; i++)
            {
                if (Members[i] != null && Members[i].Id == memberId)
                {
                    member = Members[i];
                    break;
                }
            }

            for (int i = 0; i < bookIndex; i++)
            {
                if (Books[i] != null && Books[i].Id == bookId)
                {
                    book = Books[i];
                    break;
                }
            }

            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            if (book.IsBorrowed)
            {
                Console.WriteLine($"Sorry, book '{book.Title}' is already borrowed.");
                return;
            }

            bool success = member.BorrowBook(book);

            if (success)
            {
                TotalBorrowedBooks++;

                if (transactionIndex < Transactions.Length)
                {
                    Transactions[transactionIndex] = new Transaction(
                        transactionIndex + 1,
                        book.Title,
                        member.Name,
                        DateTime.Now,
                        TransactionType.Borrow
                    );
                    transactionIndex++;
                }
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member member = null;
            Book book = null;

            for (int i = 0; i < memberIndex; i++)
            {
                if (Members[i] != null && Members[i].Id == memberId)
                {
                    member = Members[i];
                    break;
                }
            }

            for (int i = 0; i < bookIndex; i++)
            {
                if (Books[i] != null && Books[i].Id == bookId)
                {
                    book = Books[i];
                    break;
                }
            }

            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            if (!book.IsBorrowed)
            {
                Console.WriteLine($"Book '{book.Title}' is not currently borrowed.");
                return;
            }

            bool success = member.ReturnBook(book);

            if (success)
            {
                TotalBorrowedBooks--;

                double fine = member.CalculateFine(daysLate);
                Console.WriteLine($"Late Fine = {fine}");

                if (transactionIndex < Transactions.Length)
                {
                    Transactions[transactionIndex] = new Transaction(
                        transactionIndex + 1,
                        book.Title,
                        member.Name,
                        DateTime.Now,
                        TransactionType.Return
                    );
                    transactionIndex++;
                }
            }
        }
        public void PrintTransactions()
        {
            if (transactionIndex == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            for (int i = 0; i < transactionIndex; i++)
            {
                Transactions[i].Display();
            }
        }
    }
}
