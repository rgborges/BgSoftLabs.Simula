namespace BgSoftLabs.Simula.Application.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public IReadOnlyList<OrderItemDto> Items { get; set; } = [];
    public string FormattedTotal { get; set; } = string.Empty;
    public decimal RawTotal { get; set; }
    public AddressDto ShippingAddress { get; set; } = new();
}

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string FormattedUnitPrice { get; set; } = string.Empty;
    public decimal RawUnitPrice { get; set; }
}
