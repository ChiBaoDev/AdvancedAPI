using BasicAPI.Models;

namespace BasicAPI.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product> CreateAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<bool> ExistsAsync(int id);

    Task<bool> ExistsByNameAsync(string name);

    Task<bool> ExistsByNameAndCategoryAsync(string name, int categoryId);

    Task<bool> ExistsByNameAndCategoryExceptIdAsync(string name, int categoryId, int productId);

    Task<bool> CategoryExistsAsync(int categoryId);
}