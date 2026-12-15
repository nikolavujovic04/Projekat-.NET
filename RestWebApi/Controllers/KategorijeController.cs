using Application.Kategorije.Commands;
using Application.Kategorije.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]")] // api/kategorije
    [ApiController]
    [Authorize(Roles = "Admin,Magacioner")]
    public class KategorijeController : ControllerBase
    {
        private readonly ISender sender;

        public KategorijeController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetKategorije()
        {
            return Ok(await sender.Send(new GetKategorijeQuery()));
        }

        // Kategorije dodaje samo admin (vazi i pravilo sa klase, pa se moraju ispuniti oba)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> KreirajKategoriju([FromBody] KreirajKategorijuCommand cmd)
        {
            // Greske (400) obradjuje GlobalExceptionHandler
            int id = await sender.Send(cmd);
            return Created($"api/kategorije/{id}", new { Id = id });
        }
    }
}
