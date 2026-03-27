using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Category;

public class CategoryUpdateDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }=string.Empty;
}
