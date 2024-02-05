using DbContextLib;
using Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests;

public class PersonsDB_Tests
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
            PersonEntity p1 =  new PersonEntity { Id = 2, FirstName = "Michel", LastName = "Polnareff" };
            PersonEntity p2 = new PersonEntity { Id = 4, FirstName = "Antoine", LastName = "de Saint-Exupéry" };
            PersonEntity p3 = new PersonEntity { Id = 5, FirstName = "Ernest", LastName = "Hemingway" };
            PersonEntity p4 =  new PersonEntity { Id = 6, FirstName = "Lucie", LastName = "Goigoux" };

            context.Add(p1);
            context.Add(p2);
            context.Add(p3);
            context.Add(p4);
            
            context.SaveChanges();
            
            Assert.Equal(4, context.PersonEntity.Count());
            Assert.Equal("Michel", context.PersonEntity.First().FirstName );
        }
    }

    [Fact]
    public void Modify_Test()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(connection)
            .Options;
        using (var context = new LibraryContext(options))
        {
            context.Database.EnsureCreated();
            PersonEntity p1 =  new PersonEntity { Id = 2, FirstName = "Michel", LastName = "Polnareff" };
            PersonEntity p2 = new PersonEntity { Id = 4, FirstName = "Antoine", LastName = "de Saint-Exupéry" };
            PersonEntity p3 = new PersonEntity { Id = 5, FirstName = "Ernest", LastName = "Hemingway" };
            PersonEntity p4 =  new PersonEntity { Id = 6, FirstName = "Lucie", LastName = "Goigoux" };

            context.Add(p1);
            context.Add(p2);
            context.Add(p3);
            context.Add(p4);
            
            context.SaveChanges();

            var person = context.PersonEntity.First(p => p.FirstName.Equals("Lucie"));
            person.FirstName = "Lucy";
            context.SaveChanges();
            string persRemove = "Lucie";
            string persNew = "Lucy";
            Assert.Equal(0, context.PersonEntity.Count(p => p.FirstName.Equals(persRemove)));
            Assert.Equal(1, context.PersonEntity.Count(p => p.FirstName.Equals(persNew)));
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
            PersonEntity p1 =  new PersonEntity { Id = 2, FirstName = "Michel", LastName = "Polnareff" };
            PersonEntity p2 = new PersonEntity { Id = 4, FirstName = "Antoine", LastName = "de Saint-Exupéry" };
            PersonEntity p3 = new PersonEntity { Id = 5, FirstName = "Ernest", LastName = "Hemingway" };
            PersonEntity p4 =  new PersonEntity { Id = 6, FirstName = "Lucie", LastName = "Goigoux" };

            context.Add(p1);
            context.Add(p2);
            context.Add(p3);
            context.Add(p4);
            
            context.SaveChanges();

            var person = context.PersonEntity.First(p => p.FirstName.Equals("Michel"));
            context.Remove(person);
            context.SaveChanges();
            string persRemove = "Michel";
            Assert.Equal(3, context.PersonEntity.Count());
            Assert.Equal(0, context.PersonEntity.Count(p => p.FirstName.Equals(persRemove)));
        }
    }

    [Fact]
    public void Borrow_Book()
    {
        
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(connection)
            .Options;
        using (var context = new LibraryContext(options))
        {
            context.Database.EnsureCreated();
            PersonEntity p1 = new PersonEntity { Id = 2, FirstName = "Michel", LastName = "Polnareff" };
            PersonEntity p2 = new PersonEntity { Id = 4, FirstName = "Antoine", LastName = "de Saint-Exupéry" };
            PersonEntity p3 = new PersonEntity { Id = 5, FirstName = "Ernest", LastName = "Hemingway" };
            PersonEntity p4 = new PersonEntity { Id = 6, FirstName = "Lucie", LastName = "Goigoux" };

            BookEntity book1 = new BookEntity { Title = "Les Misérables", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book2 = new BookEntity
                { Title = "Demain des l'aube", Author = "Victor Hugo", Isbn = "123456789" };
            BookEntity book3 = new BookEntity
                { Title = "La nuit des temps", Author = "René Barjavel", Isbn = "123456789" };

            context.BookEntity.Add(book1);
            context.BookEntity.Add(book2);
            context.BookEntity.Add(book3);
            context.PersonEntity.Add(p1);
            context.PersonEntity.Add(p2);
            context.PersonEntity.Add(p3);
            context.PersonEntity.Add(p4);

            context.SaveChanges();

            Assert.Equal(3, context.BookEntity.Count(b => b.PersonEntityId.Equals(null)));

            var book = context.BookEntity.First(b => b.Title.Equals("La nuit des temps"));
            book.PersonEntityId = 2;
            context.SaveChanges();
            Assert.Equal(2, context.BookEntity.Count(b => b.PersonEntityId.Equals(null)));
            //Assert.Equal(1 , context.BookEntity.Count(b => b.PersonEntityId.Equals(2)));

        }
    }

    [Fact]
    public void Give_Back_Test()
    {
        
        
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(connection)
            .Options;
        
        
        using (var context = new LibraryContext(options))
        {
            context.Database.EnsureCreated();
            PersonEntity p1 = new PersonEntity { Id = 2, FirstName = "Michel", LastName = "Polnareff" };
            PersonEntity p2 = new PersonEntity { Id = 4, FirstName = "Antoine", LastName = "de Saint-Exupéry" };
            PersonEntity p3 = new PersonEntity { Id = 5, FirstName = "Ernest", LastName = "Hemingway" };
            PersonEntity p4 = new PersonEntity { Id = 6, FirstName = "Lucie", LastName = "Goigoux" };

            BookEntity book1 = new BookEntity { Title = "Les Misérables", Author = "Victor Hugo", Isbn = "123456789", PersonEntityId = 2};
            BookEntity book2 = new BookEntity { Title = "Demain des l'aube", Author = "Victor Hugo", Isbn = "123456789",  PersonEntityId = 5 };
            BookEntity book3 = new BookEntity { Title = "La nuit des temps", Author = "René Barjavel", Isbn = "123456789",  PersonEntityId = 4 };

            context.BookEntity.Add(book1);
            context.BookEntity.Add(book2);
            context.BookEntity.Add(book3);
            context.PersonEntity.Add(p1);
            context.PersonEntity.Add(p2);
            context.PersonEntity.Add(p3);
            context.PersonEntity.Add(p4);

            context.SaveChanges();
            
            Assert.Equal(4, context.PersonEntity.Count());

            Assert.Equal(3, context.BookEntity.Count());

            var lesMis = context.BookEntity.FirstOrDefault(b => b.Title == "Les Misérables");
            Assert.NotNull(lesMis);
            Assert.Equal(2, lesMis.PersonEntityId);

            var person = context.PersonEntity.FirstOrDefault(p => p.FirstName == "Ernest" && p.LastName == "Hemingway");
            Assert.NotNull(person);
            Assert.Equal(5, person.Id);
        }
    }
    
}