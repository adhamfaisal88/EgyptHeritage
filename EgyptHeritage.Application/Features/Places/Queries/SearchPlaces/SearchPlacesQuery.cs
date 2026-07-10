using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Places.Queries.SearchPlaces
{
    public record SearchPlacesQuery(string Keyword) : IRequest<IEnumerable<Place>>;
   
}
