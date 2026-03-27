using System;

namespace Domain.DTOs.Supplier;

public class SupplierResponseDto
{

    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public string Phone { get; set; }=string.Empty;
}
