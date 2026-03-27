using System;
using Domain.DTOs.Product;
using Domain.DTOs.Supplier;
using Domain.Entiti;
using Infrastructure.Data;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class SupplierService(DataContext _context, ILogger<SupplierService> _logger) : ISupplierService
{
    public async Task<List<SupplierResponseDto>> GetAllAsync()
    {
        try
        {
            var suppliers = await _context.Suppliers
                .Select(s => new SupplierResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Phone = s.Phone
                })
                .ToListAsync();

            _logger.LogInformation("Suppliers list retrieved successfully. Count: {Count}", suppliers.Count);
            return suppliers;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting suppliers list");
            throw;
        }
    }
    public async Task<SupplierResponseDto?> GetByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);

            if (supplier is null)
            {
                _logger.LogWarning("Supplier with id {Id} not found", id);
                return null;
            }

            _logger.LogInformation("Supplier with id {Id} retrieved successfully", id);

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting supplier with id {Id}", id);
            throw;
        }
    }

    public async Task<List<SupplierWithProductsDto>> GetWithProductsAsync()
    {
        try
        {
            var suppliers = await _context.Suppliers
                .Include(s => s.Products)
                    .ThenInclude(p => p.Category)
                .Select(s => new SupplierWithProductsDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Phone = s.Phone,
                    Products = s.Products.Select(p => new ProductResponseDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        QuantityInStock = p.QuantityInStock,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.Name,
                        SupplierId = p.SupplierId,
                        SupplierName = s.Name
                    }).ToList()
                })
                .ToListAsync();

            _logger.LogInformation("Suppliers with products retrieved. Count: {Count}", suppliers.Count);
            return suppliers;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting suppliers with products");
            throw;
        }
    }

    public async Task<SupplierResponseDto> CreateAsync(SupplierCreateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogWarning("Supplier name is required");
                throw new ArgumentException("Supplier name is required");
            }

            if (dto.Name.Length < 2)
            {
                _logger.LogWarning("Supplier name is too short: {Name}", dto.Name);
                throw new ArgumentException("Supplier name must be at least 2 characters");
            }

            if (dto.Name.Length > 150)
            {
                _logger.LogWarning("Supplier name is too long: {Name}", dto.Name);
                throw new ArgumentException("Supplier name cannot exceed 150 characters");
            }

            if (dto.Name.All(char.IsDigit))
            {
                _logger.LogWarning("Supplier name cannot contain only digits: {Name}", dto.Name);
                throw new ArgumentException("Supplier name cannot contain only digits");
            }

            var nameExists = await _context.Suppliers
                .AnyAsync(s => s.Name.ToLower() == dto.Name.ToLower());
            if (nameExists)
            {
                _logger.LogWarning("Supplier with name '{Name}' already exists", dto.Name);
                throw new InvalidOperationException($"Supplier with name '{dto.Name}' already exists");
            }

            if (string.IsNullOrWhiteSpace(dto.Phone))
            {
                _logger.LogWarning("Supplier phone is required");
                throw new ArgumentException("Supplier phone is required");
            }

            if (dto.Phone.Length < 7)
            {
                _logger.LogWarning("Supplier phone is too short: {Phone}", dto.Phone);
                throw new ArgumentException("Supplier phone must be at least 7 characters");
            }

            if (dto.Phone.Length > 20)
            {
                _logger.LogWarning("Supplier phone is too long: {Phone}", dto.Phone);
                throw new ArgumentException("Supplier phone cannot exceed 20 characters");
            }

            var validPhone = dto.Phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == '(' || c == ')' || c == ' ');
            if (!validPhone)
            {
                _logger.LogWarning("Supplier phone contains invalid characters: {Phone}", dto.Phone);
                throw new ArgumentException("Phone can only contain digits and + - ( ) characters");
            }

            var phoneExists = await _context.Suppliers
                .AnyAsync(s => s.Phone == dto.Phone);
            if (phoneExists)
            {
                _logger.LogWarning("Supplier with phone '{Phone}' already exists", dto.Phone);
                throw new InvalidOperationException($"Supplier with phone '{dto.Phone}' already exists");
            }

            var supplier = new Supplier
            {
                Name = dto.Name,
                Phone = dto.Phone
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Supplier created successfully with id {Id}", supplier.Id);

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating supplier");
            throw;
        }
    }

    public async Task<SupplierResponseDto> UpdateAsync(int id, SupplierUpdateDto dto)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier is null)
            {
                _logger.LogWarning("Supplier with id {Id} not found", id);
                throw new KeyNotFoundException($"Supplier with id {id} not found");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogWarning("Supplier name is required");
                throw new ArgumentException("Supplier name is required");
            }

            if (dto.Name.Length < 2)
            {
                _logger.LogWarning("Supplier name is too short: {Name}", dto.Name);
                throw new ArgumentException("Supplier name must be at least 2 characters");
            }

            if (dto.Name.Length > 150)
            {
                _logger.LogWarning("Supplier name is too long: {Name}", dto.Name);
                throw new ArgumentException("Supplier name cannot exceed 150 characters");
            }

            if (dto.Name.All(char.IsDigit))
            {
                _logger.LogWarning("Supplier name cannot contain only digits: {Name}", dto.Name);
                throw new ArgumentException("Supplier name cannot contain only digits");
            }

            var nameExists = await _context.Suppliers
                .AnyAsync(s => s.Name.ToLower() == dto.Name.ToLower() && s.Id != id);
            if (nameExists)
            {
                _logger.LogWarning("Supplier with name '{Name}' already exists", dto.Name);
                throw new InvalidOperationException($"Supplier with name '{dto.Name}' already exists");
            }

            if (string.IsNullOrWhiteSpace(dto.Phone))
            {
                _logger.LogWarning("Supplier phone is required");
                throw new ArgumentException("Supplier phone is required");
            }

            if (dto.Phone.Length < 7)
            {
                _logger.LogWarning("Supplier phone is too short: {Phone}", dto.Phone);
                throw new ArgumentException("Supplier phone must be at least 7 characters");
            }

            if (dto.Phone.Length > 20)
            {
                _logger.LogWarning("Supplier phone is too long: {Phone}", dto.Phone);
                throw new ArgumentException("Supplier phone cannot exceed 20 characters");
            }

            var validPhone = dto.Phone.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == '(' || c == ')' || c == ' ');
            if (!validPhone)
            {
                _logger.LogWarning("Supplier phone contains invalid characters: {Phone}", dto.Phone);
                throw new ArgumentException("Phone can only contain digits and + - ( ) characters");
            }

            var phoneExists = await _context.Suppliers
                .AnyAsync(s => s.Phone == dto.Phone && s.Id != id);
            if (phoneExists)
            {
                _logger.LogWarning("Supplier with phone '{Phone}' already exists", dto.Phone);
                throw new InvalidOperationException($"Supplier with phone '{dto.Phone}' already exists");
            }

            if (supplier.Name.ToLower() == dto.Name.ToLower() &&
                supplier.Phone == dto.Phone)
            {
                _logger.LogWarning("No changes detected for supplier with id {Id}", id);
                throw new InvalidOperationException("No changes detected. New values are the same as old values");
            }

            supplier.Name = dto.Name;
            supplier.Phone = dto.Phone;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Supplier with id {Id} updated successfully", id);

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Phone = supplier.Phone
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating supplier with id {Id}", id);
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

            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier is null)
            {
                _logger.LogWarning("Supplier with id {Id} not found", id);
                throw new KeyNotFoundException($"Supplier with id {id} not found");
            }

            var hasProducts = await _context.Products.AnyAsync(p => p.SupplierId == id);
            if (hasProducts)
            {
                _logger.LogWarning("Supplier with id {Id} has products and cannot be deleted", id);
                throw new InvalidOperationException(
                    $"Supplier '{supplier.Name}' has products. Remove products first before deleting");
            }

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Supplier with id {Id} deleted successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting supplier with id {Id}", id);
            throw;
        }
    }
}
