using System;
using MediatR;
using ProductCatalog.Application.DTO;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Interfaces;

namespace ProductCatalog.Application.Commands.Handlers;
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;

    public CreateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var newProduct = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity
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
}
