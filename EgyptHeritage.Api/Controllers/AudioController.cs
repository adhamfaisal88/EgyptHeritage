using EgyptHeritage.Application.Features.Audioes.Queries.GetAudioByPlaceId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EgyptHeritage.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AudioController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AudioController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{placeId}")]
        public async Task<IActionResult> GetByPlaceId(Guid placeId) =>
            Ok(await _mediator.Send(new GetAudioByPlaceIdQuery(placeId)));
    }
}
