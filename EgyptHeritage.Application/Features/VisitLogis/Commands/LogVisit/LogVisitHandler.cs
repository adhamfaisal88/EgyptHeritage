using EgyptHeritage.Application.Abstractions.IRepositories;
using MediatR;
using EgyptHeritage.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Features.VisitLogis.Commands.LogVisit
{
    public class LogVisitHandler : IRequestHandler<LogVisitCommand, bool>
    {

        private readonly IVisitLogRepository _visitLogRepository;


        public LogVisitHandler(IVisitLogRepository visitLogRepository)
        {
            _visitLogRepository = visitLogRepository;
        }


        public async Task<bool> Handle(LogVisitCommand request, CancellationToken cancellationToken)
        {

            var log = new VisitLog
            {
                UserId = request.UserId,
                PlaceId = request.PlaceId
            };

            await _visitLogRepository.AddAsync(log);
            return true;
        }
    }
}
