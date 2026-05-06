using Microsoft.EntityFrameworkCore;
using UniversityLibrary.Domain.Entities;

namespace UniversityLibrary.Infrastructure.Persistence; // This matches your folder structure

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    // Map your Domain Entities to Database Tables
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> UserEntities => Set<User>(); // Renamed to avoid confusion with Identity later
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Fluent API: Ensure ISBN is unique for books
        modelBuilder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();
    }
}
