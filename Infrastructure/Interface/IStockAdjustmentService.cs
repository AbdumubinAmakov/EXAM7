using System;
using Domain.DTOs.StockAdjustment;

namespace Infrastructure.Interface;

public interface IStockAdjustmentService
{
    Task<List<StockAdjustmentResponseDto>> GetAllAsync();
    Task<StockAdjustmentResponseDto?> GetByIdAsync(int id);
    Task<StockAdjustmentResponseDto> CreateAsync(StockAdjustmentCreateDto dto);
    Task<StockAdjustmentResponseDto> UpdateAsync(int id, StockAdjustmentUpdateDto dto);
    Task DeleteAsync(int id);
    Task<List<StockAdjustmentResponseDto>> GetHistoryByProductIdAsync(int productId);
}