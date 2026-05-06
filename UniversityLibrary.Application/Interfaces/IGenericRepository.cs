namespace UniversityLibrary.Application.Interfaces;

public interface IGenericRepository<T> where T : class
{
    // Get all records
    Task<IEnumerable<T>> GetAllAsync();
    
    // Get by ID
    Task<T?> GetByIdAsync(int id);
    
    // Create
    Task AddAsync(T entity);
    
    // Update
    void Update(T entity);
    
    // Delete
    void Delete(T entity);
    
    // Save Changes to DB
    Task<int> SaveChangesAsync();
}
 