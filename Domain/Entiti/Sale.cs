using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entiti;

public class Sale
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }=null!;

    [Range(1, int.MaxValue)]
    public int QuantitySold { get; set; }

    public DateTime SaleDate { get; set; }
}
