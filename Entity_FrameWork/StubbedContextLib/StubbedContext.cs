using DbContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace StubbedContextLib;
public class StubbedContext() : LibraryContext()
{
   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      base.OnModelCreating(modelBuilder);
      
      modelBuilder.Entity<BookEntity>().HasData(
         new BookEntity
         {
            Id = 1,
            Title = "The Hobbit",
            Author = "J.R.R. Tolkien",
            Isbn = "123456789",
            PersonEntityId = 5
         },
         
         new BookEntity
         {
            Id = 2,
            Title = "La nuit des temps",
            Author = "René Barjavel",
            Isbn = "987654321",
            PersonEntityId = 2

         },
         new BookEntity
         {
            Id = 3,
            Title = "Le seigneur des anneaux",
            Author = "J.R.R. Tolkien",
            Isbn = "123456789",
            PersonEntityId = 4
         },
         new BookEntity
            {
               Id = 4,
               Title = "Le petit prince",
               Author = "Antoine de Saint-Exupéry",
               Isbn = "123456789"
            },
         new BookEntity()
            {
               Id = 5,
               Title = "Le Vieil Homme et la Mer",
               Author = "Ernest Hemingway",
               Isbn = "123456789"
            }
         );
      
      modelBuilder.Entity<PersonEntity>().HasData(
         new PersonEntity
         {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
         },
         new PersonEntity
         {
            Id = 2,
            FirstName = "Michel",
            LastName = "Polnareff"
         },
         new PersonEntity
         {
            Id = 3,
            FirstName = "Antoine",
            LastName = "de Saint-Exupéry"
         },
         
         new PersonEntity
         {
            Id = 4,
            FirstName = "Ernest",
            LastName = "Hemingway"
         },
         new PersonEntity
            {
               Id = 5,
               FirstName = "Lucie",
               LastName = "Goigoux",
            }
      );
      
      
   }
}