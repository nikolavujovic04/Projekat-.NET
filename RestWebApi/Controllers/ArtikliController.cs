using Application.Artikli;
using Application.Artikli.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]")] // api/artikli
    [ApiController]
    public class ArtikliController : ControllerBase
    {
        private readonly ISender sender;

        public ArtikliController(ISender sender)
        {
            this.sender = sender;
        }

        [HttpPut("{sifra}/stanje")] // api/artikli/8600000000017/stanje
        public async Task<IActionResult> AzurirajStanje([FromRoute] string sifra, [FromBody] AzurirajStanjeDto dto)
        {
            // Greske (404, 400) obradjuje GlobalExceptionHandler
            await sender.Send(new AzurirajStanjeCommand
            {
                Sifra = sifra,
                PopisId = dto.PopisId,
                Kolicina = dto.Kolicina
            });
            return NoContent();
        }

        [HttpPost("popis")] // api/artikli/popis
        public async Task<IActionResult> UnesiPopis([FromBody] UnesiPopisCommand cmd)
        {
            // Cela lista u jednom zahtevu; greske (404, 400) obradjuje GlobalExceptionHandler
            await sender.Send(cmd);
            return NoContent();
        }
    }
}
