using test2.Data;
using test2.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace test2.Services;

public class BorrowingService : IBorrowingService
{
    private readonly LibraryContext _context;

    public BorrowingService(LibraryContext context)
    {
        _context = context;
    }

    public async Task ReturnBorrowingAsync(int borrowingId, DateOnly returnDate)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var borrowing = await _context.Borrowings.FindAsync(borrowingId);

            if (borrowing is null)
                throw new NotFoundException($"Borrowing with id {borrowingId} was not found.");

            if (borrowing.Status == "Returned")
                throw new ConflictException("This borrowing has already been returned.");

            if (returnDate < borrowing.BorrowDate)
                throw new ArgumentException("Return date cannot be earlier than borrow date.");

            borrowing.ReturnDate = returnDate;
            borrowing.Status = "Returned";

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
