using System;
using Domain.DTOs.Supplier;

namespace Infrastructure.Interface;

public interface ISupplierService
{
    Task<List<SupplierResponseDto>> GetAllAsync();
    Task<SupplierResponseDto?> GetByIdAsync(int id);
    Task<List<SupplierWithProductsDto>> GetWithProductsAsync();
    Task<SupplierResponseDto> CreateAsync(SupplierCreateDto dto);
    Task<SupplierResponseDto> UpdateAsync(int id, SupplierUpdateDto dto);
    Task DeleteAsync(int id);
}
