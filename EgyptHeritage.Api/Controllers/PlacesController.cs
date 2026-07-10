using EgyptHeritage.Application.Features.Places.Queries.GetAllPlaces;
using EgyptHeritage.Application.Features.Places.Queries.GetPlaceById;
using EgyptHeritage.Application.Features.Places.Queries.SearchPlaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EgyptHeritage.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PlacesController : ControllerBase
    {

        private readonly IMediator _mediator;

        public PlacesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _mediator.Send(new GetAllPlacesQuery()));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) =>
            Ok(await _mediator.Send(new GetPlaceByIdQuery(id)));

        [HttpGet("search")]
        public async Task<IActionResult> Search(string keyword) =>
            Ok(await _mediator.Send(new SearchPlacesQuery(keyword)));

    }
}
