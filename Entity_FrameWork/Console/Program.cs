// See https://aka.ms/new-console-template for more information

using DbContextLib;
using Entities;

Console.WriteLine("Hello, World!");

/*
using (var context = new LibraryContext())
{
    context.BookEntities.AddRange(
        new BookEntity()
        {
            Author = "Tony",
            Title = "Hey",
            Isbn = "lvdksjvldfs"
        },
        new BookEntity()
        {
            Author = "Antoine",
            Title = "COmment croiser son ex a la patinoire",
            Isbn = "lshqdj"
        }
    );
    context.SaveChanges();
    
    
    
}

*/

using (var context = new LibraryContext())
{
    var books = context.BookEntities;

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Author} - {book.Title} - {book.Isbn}");
    }
}