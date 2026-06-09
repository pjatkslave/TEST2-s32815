namespace test2.Services;

public interface IBorrowingService
{
    Task ReturnBorrowingAsync(int borrowingId, DateOnly returnDate);
}
