using System;

namespace Domain.DTOs.Product;

public class ProductStatisticsDto
{
    public int TotalProducts { get; set; }
    public decimal AveragePrice { get; set; }
    public int TotalSales { get; set; }
}
