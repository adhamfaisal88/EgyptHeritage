using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Favorites.Queries.GetFavoritesByUserId
{
    public class GetFavoritesByUserIdQuery(Guid UserId) : IRequest<IEnumerable<Favorite>>
    {
        public Guid UserId { get; internal set; }
    }
}
