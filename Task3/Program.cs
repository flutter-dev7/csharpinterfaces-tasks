using Task3.Services;

Book book = new Book();
book.SetAuthor("Ismoil");
string getAuthor = book.GetAuthor();
System.Console.WriteLine("Author: " + getAuthor);
book.SetTitle("Flutter");
string getTitle = book.GetTitle();
System.Console.WriteLine("Title: " + getTitle);
book.Read();
book.Borrow();
book.ReturnBook();