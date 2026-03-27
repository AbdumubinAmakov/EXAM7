using System;
using Domain.DTOs.Dashboard;
using Domain.DTOs.Product;
using Domain.DTOs.Sale;
using Domain.DTOs.StockAdjustment;
using Domain.Entiti;
using Infrastructure.Data;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class ProductService(DataContext _context, ILogger<ProductService> _logger) : IProductService
{
    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        try
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name
                })
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting products list");
            throw;
        }
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        try
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
            {
                _logger.LogWarning("Product with id {Id} not found", id);
                return null;
            }

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting product with id {Id}", id);
            throw;
        }
    }

    public async Task<ProductDetailsDto?> GetDetailsAsync(int id)
    {
        try
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Sales)
                .Include(p => p.StockAdjustments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
            {
                _logger.LogWarning("Product with id {Id} not found", id);
                return null;
            }

            return new ProductDetailsDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                QuantityInStock = product.QuantityInStock,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier.Name,
                Sales = product.Sales.Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    ProductId = s.ProductId,
                    ProductName = product.Name,
                    QuantitySold = s.QuantitySold,
                    SaleDate = s.SaleDate
                }).ToList(),
                StockAdjustments = product.StockAdjustments.Select(a => new StockAdjustmentResponseDto
                {
                    Id = a.Id,
                    ProductId = a.ProductId,
                    ProductName = product.Name,
                    AdjustmentAmount = a.AdjustmentAmount,
                    Reason = a.Reason,
                    AdjustmentDate = a.AdjustmentDate
                }).ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting product details with id {Id}", id);
            throw;
        }
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        try
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
            {
                _logger.LogWarning("Category with id {Id} not found", dto.CategoryId);
                throw new KeyNotFoundException($"Category with id {dto.CategoryId} not found");
            }

            var supplierExists = await _context.Suppliers.AnyAsync(s => s.Id == dto.SupplierId);
            if (!supplierExists)
            {
                _logger.LogWarning("Supplier with id {Id} not found", dto.SupplierId);
                throw new KeyNotFoundException($"Supplier with id {dto.SupplierId} not found");
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                QuantityInStock = dto.QuantityInStock,
                CategoryId = dto.CategoryId,
                SupplierId = dto.SupplierId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product created successfully with id {Id}", product.Id);

            return (await GetByIdAsync(product.Id))!;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.LogError(ex, "Error occurred while creating product");
            throw;
        }
    }

    public async Task<ProductResponseDto> UpdateAsync(int id, ProductUpdateDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                _logger.LogWarning("Product with id {Id} not found", id);
                throw new KeyNotFoundException($"Product with id {id} not found");
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
            {
                _logger.LogWarning("Category with id {Id} not found", dto.CategoryId);
                throw new KeyNotFoundException($"Category with id {dto.CategoryId} not found");
            }

            var supplierExists = await _context.Suppliers.AnyAsync(s => s.Id == dto.SupplierId);
            if (!supplierExists)
            {
                _logger.LogWarning("Supplier with id {Id} not found", dto.SupplierId);
                throw new KeyNotFoundException($"Supplier with id {dto.SupplierId} not found");
            }

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.QuantityInStock = dto.QuantityInStock;
            product.CategoryId = dto.CategoryId;
            product.SupplierId = dto.SupplierId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Product with id {Id} updated successfully", id);

            return (await GetByIdAsync(product.Id))!;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.LogError(ex, "Error occurred while updating product with id {Id}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                _logger.LogWarning("Product with id {Id} not found", id);
                throw new KeyNotFoundException($"Product with id {id} not found");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product with id {Id} deleted successfully", id);
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.LogError(ex, "Error occurred while deleting product with id {Id}", id);
            throw;
        }
    }

    public async Task<List<ProductResponseDto>> GetLowStockAsync()
    {
        try
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.QuantityInStock < 5)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name
                })
                .ToListAsync();

            return products;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting low stock products");
            throw;
        }
    }

    public async Task<ProductStatisticsDto> GetStatisticsAsync()
    {
        try
        {
            var totalProducts = await _context.Products.CountAsync();
            var averagePrice = await _context.Products.AverageAsync(p => p.Price);
            var totalSales = await _context.Sales.SumAsync(s => s.QuantitySold);

            return new ProductStatisticsDto
            {
                TotalProducts = totalProducts,
                AveragePrice = averagePrice,
                TotalSales = totalSales
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting product statistics");
            throw;
        }
    }
    
}