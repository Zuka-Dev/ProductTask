using System;
using MediatR;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.DTO;
using ProductCatalog.Application.Services;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.ServiceImpl;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> CreateProductAsync(ProductDto product)
    {
        var newProduct = new Product
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };

        await _productRepository.AddProductAsync(newProduct);

        return new ProductDto
        {
            Name = newProduct.Name,
            Description = newProduct.Description,
            Price = newProduct.Price,
            StockQuantity = newProduct.StockQuantity
        };
    }

    public async Task DeleteProductAsync(Guid id)
    {
        await _productRepository.DeleteProductAsync(id);
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllProductsAsync();
        return products.Select(p => new ProductDto
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity
        });
    }

    public async Task<ProductDto> GetProductAsync(Guid id)
    {
        var product = await _productRepository.GetProductByIdAsync(id);
        return new ProductDto
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
    }

    public async Task<ProductDto> UpdateProductAsync(Guid id, ProductDto product)
    {
        var existingProduct = await _productRepository.GetProductByIdAsync(id);
        if (existingProduct == null)
        {
            throw new InvalidOperationException($"Product with ID {id} not found.");
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;

        await _productRepository.UpdateProductAsync(existingProduct);
        return new ProductDto
        {
            Name = existingProduct.Name,
            Description = existingProduct.Description,
            Price = existingProduct.Price,
            StockQuantity = existingProduct.StockQuantity
        };
    }
}
