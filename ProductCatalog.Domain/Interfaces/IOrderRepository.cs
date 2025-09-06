using System;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Domain.Interfaces;

public interface IOrderRepository
{

    Task AddOrderAsync(Order order);
}
