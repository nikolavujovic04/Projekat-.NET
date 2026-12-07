using Application.Popisi.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]")] // api/popisi
    [ApiController]
    public class PopisiController : ControllerBase
    {
        private readonly ISender sender;

        public PopisiController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> KreirajPopis()
        {
            int id = await sender.Send(new KreirajPopisCommand());
            return Created($"api/popisi/{id}", new { Id = id });
        }
    }
}
