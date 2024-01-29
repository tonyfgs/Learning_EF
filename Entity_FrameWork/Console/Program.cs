// See https://aka.ms/new-console-template for more information

using DbContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using StubbedContextLib;


StubbedContext stub = new StubbedContext();
List<BookEntity> bookEntity = new List<BookEntity>();
/* Insertion Book dans bd
using (var context = new LibraryContext())
{
    bookEntity = stub.booksStub();
    foreach (var b in bookEntity)
    {
        context.BookEntity.Add(b);
    }

    context.SaveChanges();
    Console.WriteLine("Books Inserer");

}
*/

/* Lister les livres
using (var context = new LibraryContext())
{
    var books = context.BookEntities;

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Author} - {book.Title} - {book.Isbn}");
    }
}
*/


/* Lister que certain Livre dont l'auteur comment par un 'P'
using (var context = new LibraryContext())
{
    var books = context.BookEntity.Where(b => b.Author.StartsWith("P"));

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Author} - {book.Title} - {book.Isbn}");
    }
}
*/


/* Lister des livres par ordre Alphabétique

using (var context = new LibraryContext())
{
    var books = context.BookEntity.OrderBy(b => b.Author);

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Author} - {book.Title} - {book.Isbn}");
    }

}
*/

/* Modification Livre
using (var context = new LibraryContext())
{
    var books = context.BookEntity.Where(b => b.Author.StartsWith("Barjavel"));

    foreach (var book in books)
    {
        book.Isbn = "9789500416697";
        context.BookEntity.Update(book);
    }

    context.SaveChanges();


}
*/

/* Supprime les livres dont l'auteur est 'Paulo Coelho'
using (var context = new LibraryContext())
{
    var books = context.BookEntity.Where(b => b.Author.Equals("Paulo Coelho"));
    foreach (var book in books)
    {
        context.BookEntity.Remove(book);
        Console.WriteLine($"Suppression du livre id: {book.Id} dont l'auteur est : {book.Author}");
    }

    context.SaveChanges();
    
}
*/

// Permet de lister tout les livres de la bd
using (var context = new LibraryContext())
{
    var books = context.BookEntity;
    foreach (var book in books)
    {
        Console.WriteLine($"{book.Author} - {book.Title} - {book.Isbn}");
    }
    
}

