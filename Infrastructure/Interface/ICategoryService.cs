using System;
using Domain.DTOs.Category;

namespace Infrastructure.Interface;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryWithProductsDto> GetWithProductsAsync();
    Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto);
    Task<CategoryResponseDto> UpdateAsync(int id, CategoryUpdateDto dto);
    Task DeleteAsync(int id);
}
