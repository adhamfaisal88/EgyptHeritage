using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IRepositories
{
    public interface IVisitLogRepository : IGenericRepository<VisitLog>
    {
        Task<IEnumerable<VisitLog>> GetByUserIdAsync(Guid userId);
    }
}
