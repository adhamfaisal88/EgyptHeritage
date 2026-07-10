using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Places.Queries.GetPlaceById
{
    public record GetPlaceByIdQuery(Guid Id) : IRequest<Place?>;
   
}
