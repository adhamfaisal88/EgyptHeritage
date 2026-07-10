using EgyptHeritage.Application.Abstractions.IRepositories;
using EgyptHeritage.Domain.Entites;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.VisitLogis.Queries.GetVisitLogByUserId
{
    public class GetVisitLogByUserIdHandler : IRequestHandler<GetVisitLogByUserIdQuery, IEnumerable<VisitLog>>
    {

        private readonly IVisitLogRepository _visitLogRepository;

        public GetVisitLogByUserIdHandler(IVisitLogRepository visitLogRepository)
        {
            _visitLogRepository = visitLogRepository;
        }



        public async Task<IEnumerable<VisitLog>> Handle(GetVisitLogByUserIdQuery request, CancellationToken cancellationToken)
        {
            return await _visitLogRepository.GetByUserIdAsync(request.UserId);
        }
    }
}
