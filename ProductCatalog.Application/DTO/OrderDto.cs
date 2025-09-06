using System;

namespace ProductCatalog.Application.DTO;

public class OrderDto
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}