using BasicAPI.Dtos;
using BasicAPI.Models;
using BasicAPI.Repositories;

namespace BasicAPI.Services;

public class CategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories.Select(MapToResponseDto).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return null;

        return MapToResponseDto(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        var categoryName = dto.Name.Trim();

        if (await _repository.ExistsByNameAsync(categoryName))
            throw new ArgumentException("Tên danh mục đã tồn tại.");

        var category = new Category
        {
            Name = categoryName
        };

        await _repository.CreateAsync(category);

        return MapToResponseDto(category);
    }

    private static CategoryResponseDto MapToResponseDto(Category category)
    {
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }
}
