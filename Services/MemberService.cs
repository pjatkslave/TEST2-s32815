using test2.Data;
using test2.DTOs;
using Microsoft.EntityFrameworkCore;

namespace test2.Services;

public class MemberService : IMemberService
{
    private readonly LibraryContext _context;

    public MemberService(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MemberDto>> GetMembersAsync(string? email)
    {
        var query = _context.Members
            .Include(m => m.Borrowings)
                .ThenInclude(b => b.Book)
                    .ThenInclude(bk => bk.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(email))
            query = query.Where(m => m.Email.Contains(email));

        var members = await query.ToListAsync();

        return members.Select(m => new MemberDto
        {
            FirstName = m.FirstName,
            LastName = m.LastName,
            Email = m.Email,
            Phone = m.Phone,
            Borrowings = m.Borrowings.Select(b => new BorrowingDto
            {
                BorrowingId = b.BorrowingId,
                BorrowDate = b.BorrowDate,
                ReturnDate = b.ReturnDate,
                Status = b.Status,
                Book = new BookDto
                {
                    BookId = b.Book.BookId,
                    Title = b.Book.Title,
                    ISBN = b.Book.ISBN,
                    PublishedYear = b.Book.PublishedYear,
                    Author = new AuthorDto
                    {
                        FirstName = b.Book.Author.FirstName,
                        LastName = b.Book.Author.LastName,
                        Country = b.Book.Author.Country
                    }
                }
            }).ToList()
        });
    }
}
