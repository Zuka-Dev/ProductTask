using System;

namespace ProductCatalog.Application.DTO;

public class CreateOrderRequest
{
    public List<OrderItemRequest> Items { get; set; } = new();
}
public class OrderItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}