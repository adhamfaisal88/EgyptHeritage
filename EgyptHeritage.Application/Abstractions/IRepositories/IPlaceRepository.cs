using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IRepositories
{
    public interface IPlaceRepository : IGenericRepository<Place>
    {
        Task<IEnumerable<Place>> SearchAsync(string keyword);
        Task<IEnumerable<Place>> GetByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Place>> GetByCityAsync(string city);
    }
}
