using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Favorites.Queries.GetFavoritesByUserId
{
    public class GetFavoritesByUserIdHandler : IRequestHandler<GetFavoritesByUserIdQuery, IEnumerable<Favorite>>
    {

        private readonly IFavoriteRepository _favoriteRepository;


        public GetFavoritesByUserIdHandler(IFavoriteRepository favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }



        public async Task<IEnumerable<Favorite>> Handle(GetFavoritesByUserIdQuery request, CancellationToken cancellationToken)
        {
            return await _favoriteRepository.GetByUserIdAsync(request.UserId);
        }
    }
}
