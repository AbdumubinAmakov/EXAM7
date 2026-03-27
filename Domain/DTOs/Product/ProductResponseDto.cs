using System;

namespace Domain.DTOs.Product;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }=string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; }=string.Empty;
}
