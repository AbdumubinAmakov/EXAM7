using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entiti;

public class Supplier
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }=string.Empty;

    [Phone]
    [MaxLength(20)]
    public string Phone { get; set; }=string.Empty;

    public ICollection<Product> Products { get; set; }=null!;
}
