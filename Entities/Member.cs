using System.ComponentModel.DataAnnotations;

namespace test2.Entities;

public class Member
{
    public int MemberId { get; set; }

    [MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [MaxLength(9)]
    public string Phone { get; set; } = null!;

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
