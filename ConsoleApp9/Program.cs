using ConsoleApp8;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var books = new List<LibraryBook>
        {
            new LibraryBook
            {
                Book = new Book
                {
                    Title = "C# Basics",
                    Author = "John Doe",
                    BookCode = new BookCode { Section = "A", Number = 1 },
                    CreatedAt = DateTime.Now.AddDays(-3)
                }
            },
            new LibraryBook
            {
                Book = new Book
                {
                    Title = "Advanced C#",
                    Author = "Jane Smith",
                    BookCode = new BookCode { Section = "B", Number = 5 },
                    CreatedAt = DateTime.Now.AddDays(-10)
                }
            }
        };


        Console.WriteLine("Library Books:");

        foreach (var libBook in books)
        {
            var book = libBook.Book;
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Author: {book.Author}");
            Console.WriteLine($"Code: {book.BookCode}");
            Console.WriteLine($"Created At: {book.CreatedAt.ToShortDateString()}");
            Console.WriteLine($"Is New? {book.CreatedAt.IsNew()}");
            Console.WriteLine($"Borrowed? {(libBook.IsBorrowed ? "Yes" : "No")}");
            Console.WriteLine(new string('-', 30));
        }


        books[0].Borrow();
        books[0].Return();
    }
}
