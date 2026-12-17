using Application.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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

        // Novog magacionera moze da registruje samo prijavljeni admin
        [Authorize(Roles = "Admin")]
        [HttpPost("register")] // api/auth/register
        public async Task<IActionResult> Register(RegisterCommand command)
        {
            string id = await sender.Send(command);
            // 201 Created; nema GET endpointa za korisnika, pa ne saljemo adresu (Location)
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }
    }
}
