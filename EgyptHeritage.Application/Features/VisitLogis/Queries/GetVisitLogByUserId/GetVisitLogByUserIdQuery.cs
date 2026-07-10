using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.VisitLogis.Queries.GetVisitLogByUserId
{
    public class GetVisitLogByUserIdQuery(Guid UserId) : IRequest<IEnumerable<VisitLog>>
    {
        public Guid UserId { get; internal set; }
    }
}
