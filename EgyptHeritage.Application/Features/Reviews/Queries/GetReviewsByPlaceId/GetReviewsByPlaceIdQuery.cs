using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.Reviews.Queries.GetReviewsByPlaceId
{
    public class GetReviewsByPlaceIdQuery(Guid PlaceId) : IRequest<IEnumerable<Review>>
    {
        public Guid PlaceId { get; internal set; }
    }
}
