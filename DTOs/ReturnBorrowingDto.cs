using System.ComponentModel.DataAnnotations;

namespace test2.DTOs;

public class ReturnBorrowingDto
{
    [Required]
    public DateOnly ReturnDate { get; set; }
}
