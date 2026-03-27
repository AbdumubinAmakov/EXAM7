using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Product;

public class ProductUpdateDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; }=string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int SupplierId { get; set; }
}
