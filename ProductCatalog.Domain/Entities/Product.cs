using System;
using System.Numerics;

namespace ProductCatalog.Domain.Entities;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;

    public int StockQuantity { get; set; }
}
