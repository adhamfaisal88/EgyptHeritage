using MediatR;
using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Audioes.Queries.GetAudioByPlaceId
{
    public record GetAudioByPlaceIdQuery(Guid PlaceId) : IRequest<Audio?>;
   

}
