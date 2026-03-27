using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Supplier;

public class SupplierUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; }=string.Empty;

    [Required]
    [MaxLength(20)]
    [Phone]
    public string Phone { get; set; }=string.Empty;
}
