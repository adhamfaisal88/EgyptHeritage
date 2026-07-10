using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.VisitLogis.Commands.LogVisit
{
    public class LogVisitCommand(Guid UserId, Guid PlaceId) : IRequest<bool>
    {
        public Guid UserId { get; internal set; }
        public Guid PlaceId { get; internal set; }
    }
}
