namespace UniversityLibrary.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /* * Navigation property: 
     * A category can contain multiple books.
     */
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
