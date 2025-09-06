using System;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Interfaces;
using ProductCatalog.Infrastructure.DbContext;

namespace ProductCatalog.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ProductCatalogDbContext _dbContext;
    public OrderRepository(ProductCatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddOrderAsync(Order order)
    {
        await _dbContext.Orders.AddAsync(order);
        await _dbContext.SaveChangesAsync();
    }
}
