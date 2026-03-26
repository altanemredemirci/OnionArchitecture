using MediatR;
using OnionArch.Application.DTOs;

namespace OnionArch.Application.Features.Products.Queries.GetAllProducts;

public class GetAllProductsQuery : IRequest<IReadOnlyList<ProductDto>>
{
}
