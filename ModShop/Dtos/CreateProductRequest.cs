namespace ModShop.Dtos;

public sealed class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    public int DiscountPrice { get; set; }
    public Guid CategoryId { get; set; }
    public Guid BrandId { get; set; }
    public bool IsActive { get; set; }
}
