using EgyptHeritage.Domain.Entites;
using EgyptHeritage.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using EgyptHeritage.Application.Abstractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Repositories
{
    public class FavoriteRepository : GenericRepository<Favorite>, IFavoriteRepository
    {
        public FavoriteRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Favorite>> GetByUserIdAsync(Guid userId) =>

            await _context.Favorites
            .Where(f => f.UserId == userId)
            .ToListAsync();



    }
}
