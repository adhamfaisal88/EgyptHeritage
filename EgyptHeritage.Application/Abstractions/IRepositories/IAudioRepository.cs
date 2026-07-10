using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IRepositories
{
    public interface IAudioRepository : IGenericRepository<Audio>
    {
        Task<Audio?> GetByPlaceIdAsync(Guid placeId);
    }
}
