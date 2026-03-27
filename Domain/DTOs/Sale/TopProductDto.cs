using System;

namespace Domain.DTOs.Sale;

public class TopProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }=string.Empty;
    public int TotalQuantitySold { get; set; }
}
