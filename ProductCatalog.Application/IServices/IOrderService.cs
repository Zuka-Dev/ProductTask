using System;
using ProductCatalog.Application.DTO;

namespace ProductCatalog.Application.Services;

public interface IOrderService
{
    Task<OrderDto> PlaceOrderAsync(CreateOrderRequest request);
}
