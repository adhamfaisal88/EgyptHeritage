using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using EgyptHeritage.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Infrastructure.Persistence.Repositories
{
    public class VisitLogRepository : GenericRepository<VisitLog>, IVisitLogRepository
    {

        public VisitLogRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<VisitLog>> GetByUserIdAsync(Guid userId) =>
        
            await _context.VisitLogs
           .Where(v => v.UserId == userId)
           .ToListAsync();
        
    }
}
