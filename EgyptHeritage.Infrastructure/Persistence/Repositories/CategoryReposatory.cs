using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using EgyptHeritage.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Repositories
{
    public class CategoryReposatory : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryReposatory (AppDbContext Context) : base (Context) { }
    }
}
