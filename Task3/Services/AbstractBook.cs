using System;
using Task3.Interfaces;

namespace Task3.Services;

public class AbstractBook : IReadable
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public void SetTitle(string title)
    {
        Title = title;
    }
    public string GetTitle()
    {
        return Title;
    }
    public void SetAuthor(string author)
    {
        Author = author;
    }
    public string GetAuthor()
    {
        return Author;
    }
    public void Read()
    {
        System.Console.WriteLine($"I am read book {Title}");
    }
}
