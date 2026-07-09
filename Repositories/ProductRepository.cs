using BasicAPI.Data;
using BasicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(x => x.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(x => x.Id == id);
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _context.Products.AnyAsync(x => x.Name == name);
    }

    public async Task<bool> ExistsByNameAndCategoryAsync(string name, int categoryId)
    {
        return await _context.Products.AnyAsync(x => x.Name == name && x.CategoryId == categoryId);
    }

    public async Task<bool> ExistsByNameAndCategoryExceptIdAsync(string name, int categoryId, int productId)
    {
        return await _context.Products.AnyAsync(x =>
            x.Id != productId &&
            x.Name == name &&
            x.CategoryId == categoryId);
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories.AnyAsync(x => x.Id == categoryId);
    }
}