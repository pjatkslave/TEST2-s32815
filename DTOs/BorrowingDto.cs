namespace test2.DTOs;

public class BorrowingDto
{
    public int BorrowingId { get; set; }
    public BookDto Book { get; set; } = null!;
    public DateOnly BorrowDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
    public string Status { get; set; } = null!;
}
