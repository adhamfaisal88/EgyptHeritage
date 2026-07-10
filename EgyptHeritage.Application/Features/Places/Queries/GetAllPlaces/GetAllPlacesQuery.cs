using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using EgyptHeritage.Domain.Entites;

namespace EgyptHeritage.Application.Features.Places.Queries.GetAllPlaces
{
    public record GetAllPlacesQuery : IRequest<IEnumerable<Place>>;
    
}
