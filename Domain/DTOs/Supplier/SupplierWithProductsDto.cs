using System;
using Domain.DTOs.Product;

namespace Domain.DTOs.Supplier;

public class SupplierWithProductsDto
{
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public string Phone { get; set; }=string.Empty;
    public List<ProductResponseDto> Products { get; set; }=null!;
}
