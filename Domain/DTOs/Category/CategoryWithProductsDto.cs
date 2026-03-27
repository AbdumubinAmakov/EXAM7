using Domain.DTOs.Product;

namespace Domain.DTOs.Category;

public class CategoryWithProductsDto
{
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public List<ProductResponseDto> Products { get; set; }=null!;
}
