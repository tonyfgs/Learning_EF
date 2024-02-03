using Entities;
using Microsoft.EntityFrameworkCore;

namespace DbContextLib;

public class LibraryContext : DbContext
{
    
    public DbSet<BookEntity> BookEntity { get; set; }
    public DbSet<PersonEntity> PersonEntity { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite($"Data Source=Entity_FrameWork.Books.db");
    
}