namespace UniversityLibrary.Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    
    // numer of copies in stock
    public int TotalCopies { get; set; }
    
    // number of copies available for borrowing
    public int AvailableCopies { get; set; }

    // category of the book
    public int CategoryId { get; set; }
}
