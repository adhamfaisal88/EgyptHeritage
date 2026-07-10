using EgyptHeritage.Application.Features.VisitLogis.Commands.LogVisit;
using EgyptHeritage.Application.Features.VisitLogis.Queries.GetVisitLogByUserId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EgyptHeritage.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class VisitLogController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VisitLogController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetMyVisits()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _mediator.Send(new GetVisitLogByUserIdQuery(userId)));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Log(Guid placeId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _mediator.Send(new LogVisitCommand(userId, placeId)));
        }
    }
}
