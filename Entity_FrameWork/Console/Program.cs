// See https://aka.ms/new-console-template for more information

using DbContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using StubbedContextLib;

// Permet de lister tout les livres de la bd
void listLivre()
{
    using (var context = new LibraryContext())
    {
        var books = context.BookEntity;
        foreach (var book in books)
        {
            Console.WriteLine($"{book.Author} - {book.Title} - {book.Isbn} - {book.PersonEntityId}");
        }
    }
}

void listPerson()
{
    using (var context = new LibraryContext())
    {
        var persons = context.PersonEntity;
        foreach (var person in persons)
        {
            Console.WriteLine($"{person.FirstName} - {person.LastName}");
        }
    }
}


// Permet de lister tout les personnes de la bd


//Ajouter un livre à la bd
/*
using (var context = new LibraryContext())
{
    var book = new BookEntity
    {
        Title = "Les Misérables",
        Author = "Victor Hugo",
        Isbn = "123456789"
    };
    context.BookEntity.Add(book);
    context.SaveChanges();
}*/

// Modifier un livre de la bd
/*
using (var context = new LibraryContext())
{
    var book = context.BookEntity.Where(b => b.Author.Equals("Victor Hugo"));

    foreach (var books in book)
    {
        books.Title = "Demain des l'aube";
    }
    
    context.SaveChanges();
}*/


// Supprimer un livre de la bd
/*
using (var context = new LibraryContext())
{
    var book = context.BookEntity.Where(b => b.Author.Equals("Victor Hugo"));

    foreach (var books in book)
    {
        context.BookEntity.Remove(books);
        Console.WriteLine("Livre supprimé");
    }
    
    context.SaveChanges();
}*/

// Ajouter une personne à la bd
    /*
using (var context = new LibraryContext())
{
    var person = new PersonEntity
    {
        FirstName = "Tony",
        LastName = "Fages"
    };
    Console.WriteLine("Personne ajoutée à la bd");
    context.PersonEntity.Add(person);
    context.SaveChanges();
}
*/

// Modifier une personne de la bd
/*
using (var context = new LibraryContext())
{
    var perso = context.PersonEntity.Where(p => p.FirstName.Equals("Tony"));
    foreach (var person in perso)
    {
        person.FirstName = "Antoine";
        person.LastName = "Perrederie";
    }
    Console.WriteLine("Personne modifiée");
    context.SaveChanges();
}*/

// Supprimer une personne de la bd
/*
    using (var context = new LibraryContext())
    {
        var perso = context.PersonEntity.Where(p => p.FirstName.Equals("Antoine"));
        foreach (var person in perso)
        {
            context.PersonEntity.Remove(person);
            Console.WriteLine("Personne supprimée");
        }
        context.SaveChanges();
    }
    */

// Ajouter un livre à une personne
/*
    using (var context = new LibraryContext())
    {
        var book = context.BookEntity.Where(b => b.Title.Equals("La nuit des temps"));

        foreach (var books in book)
        {
            books.PersonEntityId = 6;
        }
        Console.WriteLine("Livre ajouté à une personne");
        context.SaveChanges();
    }
*/
// Supprimer un livre à une personne
/*
    using (var context = new LibraryContext())
    {
        var book = context.BookEntity.Where(b => b.Title.Equals("The Hobbit"));

        foreach (var books in book)
        {
            books.PersonEntityId = null;
        }
        Console.WriteLine("Livre supprimé à une personne");
        context.SaveChanges();
    }
    */

listLivre();
listPerson();