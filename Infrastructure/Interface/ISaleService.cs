using System;
using Domain.DTOs.Sale;

namespace Infrastructure.Interface;


public interface ISaleService
{
    Task<List<SaleResponseDto>> GetAllAsync();
    Task<SaleResponseDto?> GetByIdAsync(int id);
    Task<SaleResponseDto> CreateAsync(SaleCreateDto dto);
    Task<SaleResponseDto> UpdateAsync(int id, SaleUpdateDto dto);
    Task DeleteAsync(int id);
    Task<List<SaleResponseDto>> GetByDateAsync(DateTime fromDate, DateTime toDate);
    Task<List<TopProductDto>> GetTopProductsAsync();
}

