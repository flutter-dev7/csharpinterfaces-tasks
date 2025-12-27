using System;
using Task3.Interfaces;

namespace Task3.Services;

public class Book : AbstractBook, IBorrowable
{
    public void Borrow()
    {
        System.Console.WriteLine($"Book {Title} was borrow");
    }

    public void ReturnBook()
    {
        System.Console.WriteLine($"Book {Title} was return");
    }
}
