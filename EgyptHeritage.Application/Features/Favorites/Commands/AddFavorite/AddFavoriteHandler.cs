using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Favorites.Commands.AddFavorite
{
    public class AddFavoriteHandler : IRequestHandler<AddFavoriteCommand, bool>
    {

        private readonly IFavoriteRepository _favoriteRepository;


        public AddFavoriteHandler(IFavoriteRepository favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }



        public async Task<bool> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
        {
            var favorite = new Favorite
            {
                UserId = request.UserId,
                PlaceId = request.PlaceId
            };

            await _favoriteRepository.AddAsync(favorite);
            return true;
        }
    }
}
