using EgyptHeritage.Application.Features.Favorites.Commands.AddFavorite;
using EgyptHeritage.Application.Features.Favorites.Queries.GetFavoritesByUserId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EgyptHeritage.Api.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FavoritesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetMyFavorites()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _mediator.Send(new GetFavoritesByUserIdQuery(userId)));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add(Guid placeId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _mediator.Send(new AddFavoriteCommand(userId, placeId)));
        }

    }
}
