using System;
using ProductCatalog.Application.DTO;
using ProductCatalog.Application.Services;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Exceptions;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.ServiceImpl;

public class OrderService : IOrderService
{
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderService(IProductRepository productRepository, IOrderRepository orderRepository)
    {
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }
    public async Task<OrderDto> PlaceOrderAsync(CreateOrderRequest request)
    {
        var order = new Order { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetProductByIdAsync(item.ProductId);
            if (product.StockQuantity < item.Quantity)
                throw new InsufficientStockException(product.Name, item.Quantity, product.StockQuantity);
            order.Items.Add(new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity });
        }
        // Update stock in a transaction
        foreach (var item in request.Items)
        {
            await _productRepository.UpdateStockAsync(item.ProductId, -item.Quantity);
        }
        await _orderRepository.AddOrderAsync(order);
        return new OrderDto { Id = order.Id, CreatedAt = order.CreatedAt, Items = order.Items.Select(i => new OrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity }).ToList() };
    }
}
