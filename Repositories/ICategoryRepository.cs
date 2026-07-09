using BasicAPI.Models;

namespace BasicAPI.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category> CreateAsync(Category category);

    Task<bool> ExistsByNameAsync(string name);
}
