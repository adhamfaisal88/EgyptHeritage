using EgyptHeritage.Domain.Entites;
using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Repositories
{
    public class AudioRepository : GenericRepository<Audio>, IAudioRepository
    {

        public AudioRepository(AppDbContext context) : base(context) { }

        public async Task<Audio?> GetByPlaceIdAsync(Guid placeId) =>
            await _context.Audios
                .FirstOrDefaultAsync(a => a.PlaceId == placeId);
    }
}
