using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using EgyptHeritage.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Repositories
{
    public class PlaceRepository : GenericRepository<Place>, IPlaceRepository
    {
        public PlaceRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Place>> SearchAsync(string keyword) =>
            await _context.Places
                .Where(p => p.NameAr.Contains(keyword) || p.NameEn.Contains(keyword))
                .ToListAsync();

        public async Task<IEnumerable<Place>> GetByCategoryAsync(Guid categoryId) =>
            await _context.Places
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();

        public async Task<IEnumerable<Place>> GetByCityAsync(string city) =>
            await _context.Places
                .Where(p => p.City == city)
                .ToListAsync();
    }
}
