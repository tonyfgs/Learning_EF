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
    

}