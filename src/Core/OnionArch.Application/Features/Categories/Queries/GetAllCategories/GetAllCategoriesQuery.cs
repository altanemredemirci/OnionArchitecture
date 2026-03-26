using MediatR;
using OnionArch.Application.DTOs;

namespace OnionArch.Application.Features.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>
{
}
