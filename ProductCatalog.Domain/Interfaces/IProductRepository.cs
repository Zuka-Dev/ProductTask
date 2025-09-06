using System;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Domain.Interfaces;

public interface IProductRepository
{
    Task<Product> GetProductByIdAsync(Guid productId);
    
    Task<IEnumerable<Product>> GetAllProductsAsync();

    Task AddProductAsync(Product product);

    Task UpdateProductAsync(Product product);

    Task DeleteProductAsync(Guid productId);

    Task<bool> UpdateStockAsync(Guid productId, int quantity);
}
