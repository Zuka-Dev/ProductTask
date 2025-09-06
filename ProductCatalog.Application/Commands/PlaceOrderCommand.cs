using System;
using MediatR;
using ProductCatalog.Application.DTO;

namespace ProductCatalog.Application.Commands;

public class PlaceOrderCommand:IRequest<OrderDto>
{
    public List<OrderItemRequest> Items { get; set; } = new();
}
