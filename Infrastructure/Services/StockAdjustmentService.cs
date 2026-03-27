using System;
using Domain.DTOs.StockAdjustment;
using Domain.Entiti;
using Infrastructure.Data;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class StockAdjustmentService(DataContext _context, ILogger<StockAdjustmentService> _logger) : IStockAdjustmentService
{
    public async Task<List<StockAdjustmentResponseDto>> GetAllAsync()
    {
        try
        {
            var adjustments = await _context.StockAdjustments
                .Include(a => a.Product)
                .Select(a => new StockAdjustmentResponseDto
                {
                    Id = a.Id,
                    ProductId = a.ProductId,
                    ProductName = a.Product.Name,
                    AdjustmentAmount = a.AdjustmentAmount,
                    Reason = a.Reason,
                    AdjustmentDate = a.AdjustmentDate
                })
                .ToListAsync();

            _logger.LogInformation("StockAdjustments list retrieved successfully. Count: {Count}", adjustments.Count);
            return adjustments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting stock adjustments list");
            throw;
        }
    }

    public async Task<StockAdjustmentResponseDto?> GetByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var adjustment = await _context.StockAdjustments
                .Include(a => a.Product)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (adjustment is null)
            {
                _logger.LogWarning("StockAdjustment with id {Id} not found", id);
                return null;
            }

            _logger.LogInformation("StockAdjustment with id {Id} retrieved successfully", id);

            return new StockAdjustmentResponseDto
            {
                Id = adjustment.Id,
                ProductId = adjustment.ProductId,
                ProductName = adjustment.Product.Name,
                AdjustmentAmount = adjustment.AdjustmentAmount,
                Reason = adjustment.Reason,
                AdjustmentDate = adjustment.AdjustmentDate
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting stock adjustment with id {Id}", id);
            throw;
        }
    }
    public async Task<List<StockAdjustmentResponseDto>> GetHistoryByProductIdAsync(int productId)
    {
        try
        {
            if (productId <= 0)
            {
                _logger.LogWarning("Invalid productId: {ProductId}", productId);
                throw new ArgumentException("ProductId must be greater than 0");
            }

            var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
            if (!productExists)
            {
                _logger.LogWarning("Product with id {Id} not found", productId);
                throw new KeyNotFoundException($"Product with id {productId} not found");
            }

            var adjustments = await _context.StockAdjustments
                .Include(a => a.Product)
                .Where(a => a.ProductId == productId)
                .OrderByDescending(a => a.AdjustmentDate)
                .Select(a => new StockAdjustmentResponseDto
                {
                    Id = a.Id,
                    ProductId = a.ProductId,
                    ProductName = a.Product.Name,
                    AdjustmentAmount = a.AdjustmentAmount,
                    Reason = a.Reason,
                    AdjustmentDate = a.AdjustmentDate
                })
                .ToListAsync();

            _logger.LogInformation("StockAdjustment history retrieved for product {ProductId}. Count: {Count}",
                productId, adjustments.Count);
            return adjustments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting stock adjustment history for product {ProductId}", productId);
            throw;
        }
    }

    public async Task<StockAdjustmentResponseDto> CreateAsync(StockAdjustmentCreateDto dto)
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

            if (dto.AdjustmentAmount == 0)
            {
                _logger.LogWarning("AdjustmentAmount cannot be 0");
                throw new ArgumentException("AdjustmentAmount cannot be 0");
            }

            if (dto.AdjustmentAmount < 0 &&
                product.QuantityInStock + dto.AdjustmentAmount < 0)
            {
                _logger.LogWarning("Adjustment would result in negative stock. Current: {Current}, Adjustment: {Adjustment}",
                    product.QuantityInStock, dto.AdjustmentAmount);
                throw new InvalidOperationException(
                    $"Adjustment would result in negative stock. Current stock: {product.QuantityInStock}, Adjustment: {dto.AdjustmentAmount}");
            }

            if (Math.Abs(dto.AdjustmentAmount) > 10000)
            {
                _logger.LogWarning("AdjustmentAmount is too large: {Amount}", dto.AdjustmentAmount);
                throw new ArgumentException("AdjustmentAmount cannot exceed 10000");
            }

            if (string.IsNullOrWhiteSpace(dto.Reason))
            {
                _logger.LogWarning("Reason is required");
                throw new ArgumentException("Reason is required");
            }

            if (dto.Reason.Trim().Length < 5)
            {
                _logger.LogWarning("Reason is too short: {Reason}", dto.Reason);
                throw new ArgumentException("Reason must be at least 5 characters");
            }

            if (dto.Reason.Trim().Length > 500)
            {
                _logger.LogWarning("Reason is too long: {Reason}", dto.Reason);
                throw new ArgumentException("Reason cannot exceed 500 characters");
            }

            if (dto.AdjustmentDate == default)
            {
                _logger.LogWarning("AdjustmentDate is required");
                throw new ArgumentException("AdjustmentDate is required");
            }

            if (dto.AdjustmentDate > DateTime.UtcNow)
            {
                _logger.LogWarning("AdjustmentDate cannot be in the future: {Date}", dto.AdjustmentDate);
                throw new ArgumentException("AdjustmentDate cannot be in the future");
            }

            var adjustment = new StockAdjustment
            {
                ProductId = dto.ProductId,
                AdjustmentAmount = dto.AdjustmentAmount,
                Reason = dto.Reason.Trim(),
                AdjustmentDate = dto.AdjustmentDate
            };

            product.QuantityInStock += dto.AdjustmentAmount;

            _context.StockAdjustments.Add(adjustment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("StockAdjustment created successfully with id {Id}. New stock: {Stock}",
                adjustment.Id, product.QuantityInStock);

            return (await GetByIdAsync(adjustment.Id))!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating stock adjustment");
            throw;
        }
    }

    public async Task<StockAdjustmentResponseDto> UpdateAsync(int id, StockAdjustmentUpdateDto dto)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid id: {Id}", id);
                throw new ArgumentException("Id must be greater than 0");
            }

            var adjustment = await _context.StockAdjustments.FindAsync(id);
            if (adjustment is null)
            {
                _logger.LogWarning("StockAdjustment with id {Id} not found", id);
                throw new KeyNotFoundException($"StockAdjustment with id {id} not found");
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

            if (dto.AdjustmentAmount == 0)
            {
                _logger.LogWarning("AdjustmentAmount cannot be 0");
                throw new ArgumentException("AdjustmentAmount cannot be 0");
            }

            if (Math.Abs(dto.AdjustmentAmount) > 10000)
            {
                _logger.LogWarning("AdjustmentAmount is too large: {Amount}", dto.AdjustmentAmount);
                throw new ArgumentException("AdjustmentAmount cannot exceed 10000");
            }

            var oldAmount = adjustment.AdjustmentAmount;
            var difference = dto.AdjustmentAmount - oldAmount;

            if (product.QuantityInStock + difference < 0)
            {
                _logger.LogWarning("Adjustment would result in negative stock. Current: {Current}, Difference: {Difference}",
                    product.QuantityInStock, difference);
                throw new InvalidOperationException(
                    $"Adjustment would result in negative stock. Current stock: {product.QuantityInStock}");
            }

            if (string.IsNullOrWhiteSpace(dto.Reason))
            {
                _logger.LogWarning("Reason is required");
                throw new ArgumentException("Reason is required");
            }

            if (dto.Reason.Trim().Length < 5)
            {
                _logger.LogWarning("Reason is too short: {Reason}", dto.Reason);
                throw new ArgumentException("Reason must be at least 5 characters");
            }

            if (dto.Reason.Trim().Length > 500)
            {
                _logger.LogWarning("Reason is too long: {Reason}", dto.Reason);
                throw new ArgumentException("Reason cannot exceed 500 characters");
            }

            if (dto.AdjustmentDate == default)
            {
                _logger.LogWarning("AdjustmentDate is required");
                throw new ArgumentException("AdjustmentDate is required");
            }

            if (dto.AdjustmentDate > DateTime.UtcNow)
            {
                _logger.LogWarning("AdjustmentDate cannot be in the future: {Date}", dto.AdjustmentDate);
                throw new ArgumentException("AdjustmentDate cannot be in the future");
            }

            if (dto.AdjustmentDate < DateTime.UtcNow.AddYears(-2))
            {
                _logger.LogWarning("AdjustmentDate is too old: {Date}", dto.AdjustmentDate);
                throw new ArgumentException("AdjustmentDate cannot be older than 2 years");
            }

            if (adjustment.ProductId == dto.ProductId &&
                adjustment.AdjustmentAmount == dto.AdjustmentAmount &&
                adjustment.Reason == dto.Reason.Trim() &&
                adjustment.AdjustmentDate == dto.AdjustmentDate)
            {
                _logger.LogWarning("No changes detected for StockAdjustment with id {Id}", id);
                throw new InvalidOperationException("No changes detected. New values are the same as old values");
            }

            product.QuantityInStock += difference;

            adjustment.ProductId = dto.ProductId;
            adjustment.AdjustmentAmount = dto.AdjustmentAmount;
            adjustment.Reason = dto.Reason.Trim();
            adjustment.AdjustmentDate = dto.AdjustmentDate;

            await _context.SaveChangesAsync();

            _logger.LogInformation("StockAdjustment with id {Id} updated successfully. New stock: {Stock}",
                id, product.QuantityInStock);

            return (await GetByIdAsync(adjustment.Id))!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating stock adjustment with id {Id}", id);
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

            var adjustment = await _context.StockAdjustments.FindAsync(id);
            if (adjustment is null)
            {
                _logger.LogWarning("StockAdjustment with id {Id} not found", id);
                throw new KeyNotFoundException($"StockAdjustment with id {id} not found");
            }

            var product = await _context.Products.FindAsync(adjustment.ProductId);
            if (product is not null)
            {
                if (product.QuantityInStock - adjustment.AdjustmentAmount >= 0)
                {
                    product.QuantityInStock -= adjustment.AdjustmentAmount;
                    _logger.LogInformation("Stock restored for product {Id}. New stock: {Stock}",
                        product.Id, product.QuantityInStock);
                }
                else
                {
                    _logger.LogWarning("Cannot restore stock — would result in negative stock. Product: {Id}", product.Id);
                    throw new InvalidOperationException(
                        $"Cannot delete adjustment — restoring stock would result in negative value");
                }
            }

            _context.StockAdjustments.Remove(adjustment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("StockAdjustment with id {Id} deleted successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting stock adjustment with id {Id}", id);
            throw;
        }
    }
}