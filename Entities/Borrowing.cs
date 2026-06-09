using System.ComponentModel.DataAnnotations;

namespace test2.Entities;

public class Borrowing
{
    public int BorrowingId { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public DateOnly BorrowDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = null!;
}
