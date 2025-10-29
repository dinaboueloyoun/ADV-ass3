using System;
using System.Collections.Generic;

public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }

    public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
    {
        ISBN = _ISBN;
        Title = _Title;
        Authors = _Authors;
        PublicationDate = _PublicationDate;
        Price = _Price;
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN}, Title: {Title}, Authors: {string.Join(", ", Authors)}, Publication Date: {PublicationDate.ToShortDateString()}, Price: {Price:C}";
    }
}

public class BookFunctions
{
    public static string GetTitle(Book B)
    {
        return B.Title;
    }

    public static string GetAuthors(Book B)
    {
        return string.Join(", ", B.Authors);
    }

    public static string GetPrice(Book B)
    {
        return B.Price.ToString("C");
    }

    public static string GetISBN(Book B)
    {
        return B.ISBN;
    }

    public static string GetPublicationDate(Book B)
    {
        return B.PublicationDate.ToShortDateString();
    }
}

public class LibraryEngine
{
    public delegate string BookFunctionDelegate(Book B);

    public static void ProcessBooks(List<Book> bList, BookFunctionDelegate fPtr)
    {
        foreach (Book B in bList)
            Console.WriteLine(fPtr(B));
    }
}

public class Program
{
    public static void Main()
    {
        List<Book> books = new List<Book>()
        {
            new Book("111", "C# Basics", new string[] {"Ali", "Sara"}, new DateTime(2020, 5, 1), 150),
            new Book("222", "OOP Concepts", new string[] {"Mona"}, new DateTime(2021, 6, 10), 200)
        };

        Console.WriteLine("=== a. User Defined Delegate ===");
        LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

        Console.WriteLine("\n=== b. Using Func Delegate ===");
        LibraryEngine.ProcessBooks(books, new LibraryEngine.BookFunctionDelegate(BookFunctions.GetAuthors));

        Console.WriteLine("\n=== c. Anonymous Method ===");
        LibraryEngine.ProcessBooks(books, delegate (Book b)
        {
            return b.ISBN;
        });

        Console.WriteLine("\n=== d. Lambda Expression ===");
        LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());
    }
}
