using Application.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]")] // api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ISender sender;

        public AuthController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpPost("login")] // api/auth/login
        public async Task<IActionResult> Login(LoginCommand command)
        {
            var result = await sender.Send(command);
            return Ok(result);
        }
    }
}
