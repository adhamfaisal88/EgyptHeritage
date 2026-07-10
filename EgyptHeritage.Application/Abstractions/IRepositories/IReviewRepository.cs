using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IRepositories
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetByPlaceIdAsync(Guid placeId);
        //Task<IEnumerable<Review>> GetByPlaceIdAsync(object placeId);
    }
}
