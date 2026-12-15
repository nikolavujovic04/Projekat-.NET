using Application.Popisi.Commands;
using Application.Popisi.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]")] // api/popisi
    [ApiController]
    [Authorize(Roles = "Admin,Magacioner")]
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

        [HttpGet("{id}")] // api/popisi/1
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var p = await sender.Send(new GetPopisByIdQuery
            {
                PopisId = id
            });
            if (p == null)
            {
                return NotFound();
            }
            return Ok(p);
        }
    }
}
