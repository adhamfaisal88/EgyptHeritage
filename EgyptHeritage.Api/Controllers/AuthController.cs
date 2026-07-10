using EgyptHeritage.Application.Abstractions.IServices;
using Microsoft.AspNetCore.Mvc;

namespace EgyptHeritage.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(string name, string email, string password)
        {
            var token = await _authService.RegisterAsync(name, email, password);
            return Ok(new { token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var token = await _authService.LoginAsync(email, password);
            return Ok(new { token });
        }
    }
}
