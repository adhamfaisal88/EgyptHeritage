using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IRepositories
{
    public interface IFavoriteRepository : IGenericRepository<Favorite>
    {
        Task<IEnumerable<Favorite>> GetByUserIdAsync(Guid userId);
        //Task<IEnumerable<Favorite>> GetByUserIdAsync(object userId);
    }
}
