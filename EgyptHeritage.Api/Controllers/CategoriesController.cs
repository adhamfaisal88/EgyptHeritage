using EgyptHeritage.Application.Features.Places.Queries.GetAllPlaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;

namespace EgyptHeritage.Api.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]

    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController (IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]

        public async Task<IActionResult> GetAll() =>
            Ok(await _mediator.Send(new GetAllPlacesQuery()));

    }
}
