using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.StockAdjustment;

public class StockAdjustmentUpdateDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public int AdjustmentAmount { get; set; }

    [Required]
    [MaxLength(500)]
    public string Reason { get; set; }=string.Empty;

    [Required]
    public DateTime AdjustmentDate { get; set; }
}
