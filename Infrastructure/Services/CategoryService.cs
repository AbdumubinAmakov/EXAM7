using System;
using Domain.DTOs.Category;
using Domain.DTOs.Product;
using Domain.Entiti;
using Infrastructure.Data;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CategoryService(DataContext _context, ILogger<CategoryService> _logger) : ICategoryService
{
    
    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        try
        {
            var categories = await _context.Categories
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();

            _logger.LogInformation("Categories list retrieved successfully. Count: {Count}", categories.Count);
            return categories;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting categories list");
            throw;
        }
    }

    
    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        try
        {
            // Шарт 1: id мусбат бошад
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (category is null)
            {
                _logger.LogWarning("Category with id {Id} not found", id);
                return null;
            }

            _logger.LogInformation("Category with id {Id} retrieved successfully", id);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting category with id {Id}", id);
            throw;
        }
    }

    public async Task<List<CategoryWithProductsDto>> GetWithProductsAsync()
    {
        try
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                    .ThenInclude(p => p.Supplier)
                .Select(c => new CategoryWithProductsDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Products = c.Products.Select(p => new ProductResponseDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        QuantityInStock = p.QuantityInStock,
                        CategoryId = p.CategoryId,
                        CategoryName = c.Name,
                        SupplierId = p.SupplierId,
                        SupplierName = p.Supplier.Name
                    }).ToList()
                })
                .ToListAsync();

            _logger.LogInformation("Categories with products retrieved. Count: {Count}", categories.Count);
            return categories;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting categories with products");
            throw;
        }
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogWarning("Category name is required");
                throw new ArgumentException("Category name is required");
            }

            if (dto.Name.Trim().Length < 2)
            {
                _logger.LogWarning("Category name is too short: {Name}", dto.Name);
                throw new ArgumentException("Category name must be at least 2 characters");
            }

            if (dto.Name.Trim().Length > 100)
            {
                _logger.LogWarning("Category name is too long: {Name}", dto.Name);
                throw new ArgumentException("Category name cannot exceed 100 characters");
            }

            var nameExists = await _context.Categories
                .AnyAsync(c => c.Name == dto.Name.Trim());
            if (nameExists)
            {
                _logger.LogWarning("Category with name '{Name}' already exists", dto.Name);
                throw new InvalidOperationException($"Category with name '{dto.Name}' already exists");
            }

            if (dto.Name.Trim().All(char.IsDigit))
            {
                _logger.LogWarning("Category name cannot contain only digits: {Name}", dto.Name);
                throw new ArgumentException("Category name cannot contain only digits");
            }

            var category = new Category
            {
                Name = dto.Name.Trim()
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Category created successfully with id {Id}", category.Id);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating category");
            throw;
        }
    }

    public async Task<CategoryResponseDto> UpdateAsync(int id, CategoryUpdateDto dto)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                _logger.LogWarning("Category with id {Id} not found", id);
                throw new KeyNotFoundException($"Category with id {id} not found");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogWarning("Category name is required");
                throw new ArgumentException("Category name is required");
            }

            if (dto.Name.Trim().Length < 2)
            {
                _logger.LogWarning("Category name is too short: {Name}", dto.Name);
                throw new ArgumentException("Category name must be at least 2 characters");
            }

            if (dto.Name.Trim().Length > 100)
            {
                _logger.LogWarning("Category name is too long: {Name}", dto.Name);
                throw new ArgumentException("Category name cannot exceed 100 characters");
            }

            var nameExists = await _context.Categories
                .AnyAsync(c => c.Name == dto.Name.Trim() && c.Id != id);
            if (nameExists)
            {
                _logger.LogWarning("Category with name '{Name}' already exists", dto.Name);
                throw new InvalidOperationException($"Category with name '{dto.Name}' already exists");
            }

            if (dto.Name.Trim().All(char.IsDigit))
            {
                _logger.LogWarning("Category name cannot contain only digits: {Name}", dto.Name);
                throw new ArgumentException("Category name cannot contain only digits");
            }

            if (category.Name == dto.Name.Trim())
            {
                _logger.LogWarning("New name is the same as old name: {Name}", dto.Name);
                throw new InvalidOperationException("New name cannot be the same as the old name");
            }

            category.Name = dto.Name.Trim();

            await _context.SaveChangesAsync();

            _logger.LogInformation("Category with id {Id} updated successfully", id);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating category with id {Id}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                _logger.LogWarning("Category with id {Id} not found", id);
                throw new KeyNotFoundException($"Category with id {id} not found");
            }

            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                _logger.LogWarning("Category with id {Id} has products and cannot be deleted", id);
                throw new InvalidOperationException(
                    $"Category '{category.Name}' has products. Remove products first before deleting");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Category with id {Id} deleted successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting category with id {Id}", id);
            throw;
        }
    }

    Task<CategoryWithProductsDto> ICategoryService.GetWithProductsAsync()
    {
        throw new NotImplementedException();
    }
}
