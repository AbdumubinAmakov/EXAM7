using System;
using Domain.DTOs.Sale;
using Domain.Entiti;
using Infrastructure.Data;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;


public class SaleService(DataContext _context, ILogger<SaleService> _logger) : ISaleService
{
    public async Task<List<SaleResponseDto>> GetAllAsync()
    {
        try
        {
            var sales = await _context.Sales
                .Include(s => s.Product)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductId = s.ProductId,
                    ProductName = s.Product.Name,
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                })
                .ToListAsync();

            _logger.LogInformation("Sales list retrieved successfully. Count: {Count}", sales.Count);
            return sales;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting sales list");
            throw;
        }
    }
    public async Task<SaleResponseDto?> GetByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var sale = await _context.Sales
                .Include(s => s.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale is null)
            {
                _logger.LogWarning("Sale with id {Id} not found", id);
                return null;
            }

            _logger.LogInformation("Sale with id {Id} retrieved successfully", id);

            return new SaleResponseDto
            {
                Id = sale.Id,
                ProductId = sale.ProductId,
                ProductName = sale.Product.Name,
                QuantitySold = sale.QuantitySold,
                SaleDate = sale.SaleDate
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting sale with id {Id}", id);
            throw;
        }
    }

    public async Task<SaleResponseDto> CreateAsync(SaleCreateDto dto)
    {
        try
        {
            if (dto.ProductId <= 0)
            {
                _logger.LogWarning("Invalid ProductId: {ProductId}", dto.ProductId);
                throw new ArgumentException("ProductId must be greater than 0");
            }

            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product is null)
            {
                _logger.LogWarning("Product with id {Id} not found", dto.ProductId);
                throw new KeyNotFoundException($"Product with id {dto.ProductId} not found");
            }

            if (dto.QuantitySold <= 0)
            {
                _logger.LogWarning("QuantitySold must be greater than 0. Value: {Value}", dto.QuantitySold);
                throw new ArgumentException("QuantitySold must be greater than 0");
            }

            if (product.QuantityInStock == 0)
            {
                _logger.LogWarning("Product with id {Id} is out of stock", dto.ProductId);
                throw new InvalidOperationException($"Product '{product.Name}' is out of stock");
            }

            if (dto.QuantitySold > product.QuantityInStock)
            {
                _logger.LogWarning("Not enough stock. Available: {Available}, Requested: {Requested}",
                    product.QuantityInStock, dto.QuantitySold);
                throw new InvalidOperationException(
                    $"Not enough stock. Available: {product.QuantityInStock}, Requested: {dto.QuantitySold}");
            }

            if (dto.SaleDate == default)
            {
                _logger.LogWarning("SaleDate is required");
                throw new ArgumentException("SaleDate is required");
            }

            if (dto.SaleDate > DateTime.UtcNow)
            {
                _logger.LogWarning("SaleDate cannot be in the future. Value: {Value}", dto.SaleDate);
                throw new ArgumentException("SaleDate cannot be in the future");
            }

            var sale = new Sale
            {
                ProductId = dto.ProductId,
                QuantitySold = dto.QuantitySold,
                SaleDate = dto.SaleDate
            };

            product.QuantityInStock -= dto.QuantitySold;

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Sale created successfully with id {Id}. Stock updated: {Stock}",
                sale.Id, product.QuantityInStock);

            return (await GetByIdAsync(sale.Id))!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating sale");
            throw;
        }
    }
    public async Task<SaleResponseDto> UpdateAsync(int id, SaleUpdateDto dto)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var sale = await _context.Sales.FindAsync(id);
            if (sale is null)
            {
                _logger.LogWarning("Sale with id {Id} not found", id);
                throw new KeyNotFoundException($"Sale with id {id} not found");
            }

            if (dto.ProductId <= 0)
            {
                _logger.LogWarning("Invalid ProductId: {ProductId}", dto.ProductId);
                throw new ArgumentException("ProductId must be greater than 0");
            }

            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product is null)
            {
                _logger.LogWarning("Product with id {Id} not found", dto.ProductId);
                throw new KeyNotFoundException($"Product with id {dto.ProductId} not found");
            }

            if (dto.QuantitySold <= 0)
            {
                _logger.LogWarning("QuantitySold must be greater than 0. Value: {Value}", dto.QuantitySold);
                throw new ArgumentException("QuantitySold must be greater than 0");
            }

            var oldQuantity = sale.QuantitySold;
            var difference = dto.QuantitySold - oldQuantity;

            if (difference > 0 && product.QuantityInStock < difference)
            {
                _logger.LogWarning("Not enough stock. Available: {Available}, Needed: {Needed}",
                    product.QuantityInStock, difference);
                throw new InvalidOperationException(
                    $"Not enough stock. Available: {product.QuantityInStock}, Needed: {difference}");
            }

            if (dto.SaleDate == default)
            {
                _logger.LogWarning("SaleDate is required");
                throw new ArgumentException("SaleDate is required");
            }

            if (dto.SaleDate > DateTime.UtcNow)
            {
                _logger.LogWarning("SaleDate cannot be in the future. Value: {Value}", dto.SaleDate);
                throw new ArgumentException("SaleDate cannot be in the future");
            }

            product.QuantityInStock -= difference;

            sale.ProductId = dto.ProductId;
            sale.QuantitySold = dto.QuantitySold;
            sale.SaleDate = dto.SaleDate;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Sale with id {Id} updated successfully", id);

            return (await GetByIdAsync(sale.Id))!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating sale with id {Id}", id);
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

            var sale = await _context.Sales.FindAsync(id);
            if (sale is null)
            {
                _logger.LogWarning("Sale with id {Id} not found", id);
                throw new KeyNotFoundException($"Sale with id {id} not found");
            }

            var product = await _context.Products.FindAsync(sale.ProductId);
            if (product is not null)
            {
                product.QuantityInStock += sale.QuantitySold;
                _logger.LogInformation("Stock restored for product {Id}. New stock: {Stock}",
                    product.Id, product.QuantityInStock);
            }

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Sale with id {Id} deleted successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting sale with id {Id}", id);
            throw;
        }
    }

    public async Task<List<SaleResponseDto>> GetByDateAsync(DateTime fromDate, DateTime toDate)
    {
        try
        {
            if (fromDate == default)
            {
                _logger.LogWarning("fromDate is required");
                throw new ArgumentException("fromDate is required");
            }

            if (toDate == default)
            {
                _logger.LogWarning("toDate is required");
                throw new ArgumentException("toDate is required");
            }

            if (fromDate > toDate)
            {
                _logger.LogWarning("fromDate cannot be greater than toDate");
                throw new ArgumentException("fromDate cannot be greater than toDate");
            }

            if ((toDate - fromDate).TotalDays > 365)
            {
                _logger.LogWarning("Date range cannot exceed 1 year");
                throw new ArgumentException("Date range cannot exceed 1 year");
            }

            if (toDate > DateTime.UtcNow)
            {
                _logger.LogWarning("toDate cannot be in the future");
                throw new ArgumentException("toDate cannot be in the future");
            }

            var sales = await _context.Sales
                .Include(s => s.Product)
                .Where(s => s.SaleDate >= fromDate && s.SaleDate <= toDate)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductId = s.ProductId,
                    ProductName = s.Product.Name,
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                })
                .ToListAsync();

            _logger.LogInformation("Sales by date retrieved. Count: {Count}", sales.Count);
            return sales;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting sales by date");
            throw;
        }
    }

    public async Task<List<TopProductDto>> GetTopProductsAsync()
    {
        try
        {
            var topProducts = await _context.Sales
                .GroupBy(s => new { s.ProductId, s.Product.Name })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantitySold = g.Sum(s => s.QuantitySold)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(5)
                .ToListAsync();

            _logger.LogInformation("Top products retrieved. Count: {Count}", topProducts.Count);
            return topProducts;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting top products");
            throw;
        }
    }

}
