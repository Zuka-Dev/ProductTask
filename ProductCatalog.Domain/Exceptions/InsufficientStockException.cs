using System;

namespace ProductCatalog.Domain.Exceptions;

public class InsufficientStockException : Exception
{
    public InsufficientStockException(string productName, int requestedQuantity, int availableQuantity)
        : base($"Insufficient stock for product {productName}. Requested: {requestedQuantity}, Available: {availableQuantity}")
    {
    }
}
