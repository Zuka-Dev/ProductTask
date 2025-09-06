using System;
using ProductCatalog.Application.DTO;

namespace ProductCatalog.Application.Services;

public interface IProductService
{
    Task<ProductDto> GetProductAsync(Guid id);
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto> CreateProductAsync(ProductDto product);
    Task<ProductDto> UpdateProductAsync(Guid id, ProductDto product);
    Task DeleteProductAsync(Guid id);
}
