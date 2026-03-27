using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Sale;

public class SaleCreateDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int QuantitySold { get; set; }

    [Required]
    public DateTime SaleDate { get; set; }
}
