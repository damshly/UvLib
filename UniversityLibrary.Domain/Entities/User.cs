namespace UniversityLibrary.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /* * User roles: e.g., "Student", "Admin"
     * In a real project, we use Identity, but we define the relationship here.
     */
    public string Role { get; set; } = "Student";

    /* * Navigation property for tracking borrowed books.
     */
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
