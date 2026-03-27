using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entiti;

public class Product
{
    // public int Id{get;set;}

    // [Required]
    // [MaxLength(100)]
    // public string Name{get;set;}=string.Empty;

    // [Required]
    // [Range(0.01, double.MaxValue)]
    // public decimal Price{get;set;}

    // [Range(0.01, double.MaxValue)]
    // public int QuantityInStock{get;set;}
    // public int CategoryId{get;set;}
    // public int SupplierId{get;set;}

    // //Navigation Property
    // public ICollection<Sale>{get;set;}

    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }=string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }=null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; }=null!;

    public ICollection<Sale> Sales { get; set; }=null!;
    public ICollection<StockAdjustment> StockAdjustments { get; set; }=null!;
}