using Microsoft.EntityFrameworkCore;

namespace LibraryGrpcServer.Models;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(
        DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }


    public DbSet<Reader> Readers => Set<Reader>();

    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Loan> Loans => Set<Loan>();


    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reader>()
            .HasKey(r => r.Id);


        modelBuilder.Entity<Author>()
            .HasKey(a => a.Id);


        modelBuilder.Entity<Book>()
            .HasKey(b => b.Id);


        modelBuilder.Entity<Loan>()
            .HasKey(l => l.Id);


        modelBuilder.Entity<Book>()
            .Property(b => b.Price)
            .HasPrecision(18, 2);


        modelBuilder.Entity<Book>()
            .HasMany(b => b.Authors)
            .WithMany(a => a.Books)

            .UsingEntity<Dictionary<string, object>>(
                "BookAuthors",

                j => j
                    .HasOne<Author>()
                    .WithMany()
                    .HasForeignKey("AuthorId"),

                j => j
                    .HasOne<Book>()
                    .WithMany()
                    .HasForeignKey("BookId")
            );


        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Reader)

            .WithMany(r => r.Loans)

            .HasForeignKey(l => l.ReaderId)

            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Book)

            .WithMany(b => b.Loans)

            .HasForeignKey(l => l.BookId)

            .OnDelete(DeleteBehavior.Restrict);


        // INDEXES

        modelBuilder.Entity<Loan>()
            .HasIndex(l => l.ReaderId);


        modelBuilder.Entity<Loan>()
            .HasIndex(l => l.BookId);


        modelBuilder.Entity<Reader>()
            .HasIndex(r => r.LastName);


        modelBuilder.Entity<Author>()
            .HasIndex(a => a.LastName);


        modelBuilder.Entity<Book>()
            .HasIndex(b => b.Title);
    }
}