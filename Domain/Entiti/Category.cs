using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entiti;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; }=string.Empty;

    public ICollection<Product> Products { get; set; }=null!;
}
