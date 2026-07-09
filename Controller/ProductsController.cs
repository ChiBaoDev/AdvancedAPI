using Microsoft.AspNetCore.Mvc;
using BasicAPI.Dtos;
using BasicAPI.Services;
using BasicAPI.Common;
namespace BasicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound();

            return Ok(new ApiResponse<ProductResponseDto>()
        {
            Success = true,
            Message = "Get products successfully",
            Data = result
        });
    }
    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                new ApiResponse<ProductResponseDto>()
                {
                    Success = true,
                    Message = "Product created successfully",
                    Data = result
                });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<ProductResponseDto>>()
        {
            Success = true,
            Message = "Get products successfully",
            Data = result
        });

    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result == null)
                return NotFound();

            return Ok(new ApiResponse<ProductResponseDto>()
            {
                Success = true,
                Message = "Get products successfully",
                Data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product deleted successfully",
            Data = null
        });
    }
}
