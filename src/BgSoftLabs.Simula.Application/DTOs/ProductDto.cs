namespace BgSoftLabs.Simula.Application.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string FormattedPrice { get; set; } = string.Empty;
    public decimal RawPrice { get; set; }
    public int Stock { get; set; }
    public double Rating { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
}
