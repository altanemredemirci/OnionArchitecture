using AutoMapper;
using OnionArch.Application.DTOs;
using OnionArch.Application.Features.Products.Commands.CreateProduct;
using OnionArch.Application.Features.Products.Commands.UpdateProduct;
using OnionArch.Application.Features.Categories.Commands.CreateCategory;
using OnionArch.Domain.Entities;

namespace OnionArch.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product Mappings
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<CreateProductCommand, Product>();
        CreateMap<UpdateProductCommand, Product>();

        // Category Mappings
        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));

        CreateMap<CreateCategoryCommand, Category>();
    }
}
