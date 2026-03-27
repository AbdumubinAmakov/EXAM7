using System;
using Domain.DTOs.Dashboard;
using Domain.DTOs.Product;

namespace Infrastructure.Interface;

    public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductDetailsDto?> GetDetailsAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);
    Task<ProductResponseDto> UpdateAsync(int id, ProductUpdateDto dto);
    Task DeleteAsync(int id);
    Task<List<ProductResponseDto>> GetLowStockAsync();
    Task<ProductStatisticsDto> GetStatisticsAsync();
}
