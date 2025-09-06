using System;
using MediatR;
using ProductCatalog.Application.DTO;

namespace ProductCatalog.Application.Commands;

public class CreateProductCommand : IRequest<ProductDto>
{
    public CreateProductCommand(string name, string description, decimal price, int stockQuantity)
    {
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
