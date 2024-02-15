using Entities;
using Microsoft.EntityFrameworkCore;

namespace DbContextLib;

public class LibraryContext : DbContext
{
    
    public LibraryContext()
        : base()
    { }

    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    { }
    
    public DbSet<BookEntity> BooksSet { get; set; }
    public DbSet<PersonEntity> PersonsSet { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source=Entity_FrameWork.Books.db");
        }
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BookEntity>()
            .HasKey(n => n.Id);

        modelBuilder.Entity<BookEntity>()
            .Property(n => n.Id)
            .ValueGeneratedOnAdd();


        modelBuilder.Entity<BookEntity>()

            .HasOne(n => n.PersonEntity)

            .WithMany(n => n.Books)
            .HasForeignKey(e => e.PersonEntityId)
            .IsRequired(false);
        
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