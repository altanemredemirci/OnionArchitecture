using OnionArch.Domain.Entities;
using OnionArch.Domain.Repositories;
using OnionArch.Persistence.Context;

namespace OnionArch.Persistence.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }
}
