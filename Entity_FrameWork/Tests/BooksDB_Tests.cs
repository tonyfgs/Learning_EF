using DbContextLib;
using Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests;

public class BooksDB_Tests
{
    [Fact]
    public void Add_Test()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new LibraryContext(options))
        {
            context.Database.EnsureCreated();
            
            BookEntity book1 = new BookEntity { Title = "Les Misérables", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book2 = new BookEntity { Title = "Demain des l'aube", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book3 = new BookEntity { Title = "La nuit des temps", Author = "René Barjavel", Isbn = "123456789" };
            
            context.BookEntity.Add(book1);
            context.BookEntity.Add(book2);
            context.BookEntity.Add(book3);

            context.SaveChanges();
        }
        
        using (var context = new LibraryContext(options))
        {
            Assert.Equal(3, context.BookEntity.Count());
            Assert.Equal("Victor Hugo", context.BookEntity.First().Author); 
            Assert.Equal("Les Misérables", context.BookEntity.First().Title);
        }
    }

    [Fact]
    public void Modify_Book()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(connection)
            .Options;
        
        using (var context = new LibraryContext(options))
        {
            context.Database.EnsureCreated();
            
            
            BookEntity book1 = new BookEntity { Title = "Les Misérables", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book2 = new BookEntity { Title = "Demain des l'aube", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book3 = new BookEntity { Title = "La nuit des temps", Author = "René Barjavel", Isbn = "123456789" };
            
            context.BookEntity.Add(book1);
            context.BookEntity.Add(book2);
            context.BookEntity.Add(book3);

            context.SaveChanges();
        }

        using (var context = new LibraryContext())
        {
            string aut = "Victor Hugo";

            var sorry = context.BookEntity.Where(b => b.Title.Equals("Les Misérables"));
            foreach (var book in sorry)
            {
                book.Title = "Les Pas Misérables"; // Je suis désolé Monsieur Hugo
                Console.WriteLine("Book Changé");
            }
            
            context.SaveChanges();
            string abération = "Les Pas Misérables";
            string chefdoeuvre = "Les Misérables";
            Assert.Equal(2,context.BookEntity.Count(b => b.Author.Equals(aut)));
            Assert.Equal(1,context.BookEntity.Count(b => b.Title.Equals(abération)));
            Assert.Equal(0,context.BookEntity.Count(b => b.Title.Equals(chefdoeuvre)));

        }
        
    }

    [Fact]
    public void Remove_Test()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new LibraryContext(options))
        {
            context.Database.EnsureCreated();


            BookEntity book1 = new BookEntity { Title = "Les Misérables", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book2 = new BookEntity
                { Title = "Demain des l'aube", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book3 = new BookEntity
                { Title = "La nuit des temps", Author = "René Barjavel", Isbn = "123456789" };

            context.BookEntity.Add(book1);
            context.BookEntity.Add(book2);
            context.BookEntity.Add(book3);

            context.SaveChanges();
        }

        using (var context = new LibraryContext(options))
        {
            var books = context.BookEntity.Where(b => b.Title.Equals("Les Misérables"));
            context.Remove(books.First());
            context.SaveChanges();
            string aut = "Victor Hugo";
            string chefdoeuvre = "Les Misérables";
            Assert.Equal(1,context.BookEntity.Count(b => b.Author.Equals(aut)));
            Assert.Equal(0,context.BookEntity.Count(b => b.Title.Equals(chefdoeuvre)));

        }
    }
}