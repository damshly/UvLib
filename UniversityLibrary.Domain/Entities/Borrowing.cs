namespace UniversityLibrary.Domain.Entities;

public class Borrowing
{
    public int Id { get; set; }
    
    // Foreign Keys
    public int BookId { get; set; }
    public int UserId { get; set; }

    // Business Logic Dates
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; } // Nullable if not returned yet

    /* * Navigation properties for EF Core relations.
     */
    public Book Book { get; set; } = null!;
    public User User { get; set; } = null!;
}
