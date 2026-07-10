using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Favorites.Commands.AddFavorite
{
    public record AddFavoriteCommand(Guid UserId, Guid PlaceId) : IRequest<bool>;


}
