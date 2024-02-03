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
            PersonEntityId = 1
         },
         
         new BookEntity
         {
            Id = 2,
            Title = "La nuit des temps",
            Author = "René Barjavel",
            Isbn = "987654321"

         },
         new BookEntity
         {
            Id = 3,
            Title = "Le seigneur des anneaux",
            Author = "J.R.R. Tolkien",
            Isbn = "123456789"
            
         },
         new BookEntity
            {
               Id = 5,
               Title = "Le petit prince",
               Author = "Antoine de Saint-Exupéry",
               Isbn = "123456789"
            },
         new BookEntity()
            {
               Id = 6,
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
            LastName = "Doe"
         },
         new PersonEntity
         {
            Id = 2,
            FirstName = "Michel",
            LastName = "Polnareff"
         },
         new PersonEntity
         {
            Id = 4,
            FirstName = "Antoine",
            LastName = "de Saint-Exupéry"
         },
         
         new PersonEntity
         {
            Id = 5,
            FirstName = "Ernest",
            LastName = "Hemingway"
         },
         new PersonEntity
            {
               Id = 6,
               FirstName = "Lucie",
               LastName = "Goigoux"
            }
      );
      
      // Configuration des identifiants lors de l'insertion d'une nouvelle personne.
      modelBuilder.Entity<PersonEntity>()
         .Property(p => p.Id)
         .ValueGeneratedOnAdd();

      modelBuilder.Entity<BookEntity>()
         .Property(b => b.Id)
         .ValueGeneratedOnAdd();

      // Définition de la relation facultative un-à-plusieurs (one-to-many).
      modelBuilder.Entity<PersonEntity>()
         .HasMany(p => p.Books)
         .WithOne(b => b.PersonEntity)
         .HasForeignKey(t => t.PersonEntityId)
         .IsRequired(false);
   }
}