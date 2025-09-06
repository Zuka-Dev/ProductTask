using System;
using MediatR;
using ProductCatalog.Application.DTO;

namespace ProductCatalog.Application.Queries;

//Write a mediatr query to get a product by id
public class GetProductQuery : IRequest<ProductDto>
{
    public Guid Id { get; set; }

    public GetProductQuery(Guid id)
    {
        Id = id;
    }

}
