using EgyptHeritage.Application.Features.Reviews.Commands.AddReview;
using EgyptHeritage.Application.Features.Reviews.Queries.GetReviewsByPlaceId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EgyptHeritage.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReviewsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{placeId}")]
        public async Task<IActionResult> GetByPlaceId(Guid placeId) =>
            Ok(await _mediator.Send(new GetReviewsByPlaceIdQuery(placeId)));

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add(Guid placeId, int rating, string comment)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _mediator.Send(new AddReviewCommand(userId, placeId, rating, comment)));
        }
    }
}
