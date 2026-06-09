using test2.Entities;
using Microsoft.EntityFrameworkCore;

namespace test2.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>()
            .HasKey(r => new { r.MemberId, r.BookId });

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Member)
            .WithMany(m => m.Reviews)
            .HasForeignKey(r => r.MemberId);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Book)
            .WithMany(b => b.Reviews)
            .HasForeignKey(r => r.BookId);

        modelBuilder.Entity<Author>().HasData(
            new Author { AuthorId = 1, FirstName = "Author1", LastName = "Surname1", Country = "Country1", BirthYear = 1950 },
            new Author { AuthorId = 2, FirstName = "Author2", LastName = "Surname2", Country = "Country2", BirthYear = 1960 },
            new Author { AuthorId = 3, FirstName = "Author3", LastName = "Surname3", Country = "Country3", BirthYear = 1970 },
            new Author { AuthorId = 4, FirstName = "Author4", LastName = "Surname4", Country = "Country4", BirthYear = 1980 }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { BookId = 1, Title = "Book1", ISBN = "1111111111111", PublishedYear = 2000, AuthorId = 1 },
            new Book { BookId = 2, Title = "Book2", ISBN = "2222222222222", PublishedYear = 2001, AuthorId = 2 },
            new Book { BookId = 3, Title = "Book3", ISBN = "3333333333333", PublishedYear = 2002, AuthorId = 3 },
            new Book { BookId = 4, Title = "Book4", ISBN = "4444444444444", PublishedYear = 2003, AuthorId = 4 },
            new Book { BookId = 5, Title = "Book5", ISBN = "5555555555555", PublishedYear = 2004, AuthorId = 2 }
        );

        modelBuilder.Entity<Member>().HasData(
            new Member { MemberId = 1, FirstName = "Member1", LastName = "Lastname1", Email = "member1@example.com", Phone = "111111111" },
            new Member { MemberId = 2, FirstName = "Member2", LastName = "Lastname2", Email = "member2@example.com", Phone = "222222222" },
            new Member { MemberId = 3, FirstName = "Member3", LastName = "Lastname3", Email = "member3@example.com", Phone = "333333333" },
            new Member { MemberId = 4, FirstName = "Member4", LastName = "Lastname4", Email = "member4@example.com", Phone = "444444444" },
            new Member { MemberId = 5, FirstName = "Member5", LastName = "Lastname5", Email = "member5@example.com", Phone = "555555555" }
        );

        modelBuilder.Entity<Borrowing>().HasData(
            new Borrowing { BorrowingId = 1, MemberId = 1, BookId = 1, BorrowDate = new DateOnly(2026, 5, 1), ReturnDate = new DateOnly(2026, 5, 15), Status = "Returned" },
            new Borrowing { BorrowingId = 2, MemberId = 2, BookId = 2, BorrowDate = new DateOnly(2026, 5, 10), ReturnDate = null, Status = "Active" },
            new Borrowing { BorrowingId = 3, MemberId = 3, BookId = 3, BorrowDate = new DateOnly(2026, 5, 12), ReturnDate = new DateOnly(2026, 5, 20), Status = "Returned" },
            new Borrowing { BorrowingId = 4, MemberId = 1, BookId = 4, BorrowDate = new DateOnly(2026, 6, 1), ReturnDate = null, Status = "Active" },
            new Borrowing { BorrowingId = 5, MemberId = 4, BookId = 5, BorrowDate = new DateOnly(2026, 5, 25), ReturnDate = null, Status = "Active" }
        );

        modelBuilder.Entity<Review>().HasData(
            new Review { MemberId = 1, BookId = 1, Rating = 5, Comment = "Comment1", ReviewDate = new DateOnly(2026, 5, 16) },
            new Review { MemberId = 2, BookId = 2, Rating = 4, Comment = "Comment2", ReviewDate = new DateOnly(2026, 5, 18) },
            new Review { MemberId = 3, BookId = 3, Rating = 5, Comment = "Comment3", ReviewDate = new DateOnly(2026, 5, 22) },
            new Review { MemberId = 1, BookId = 2, Rating = 3, Comment = "Comment4", ReviewDate = new DateOnly(2026, 5, 20) }
        );
    }
}
