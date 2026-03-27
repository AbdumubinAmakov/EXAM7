using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Category;

public class CategoryCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }=string.Empty;
}
