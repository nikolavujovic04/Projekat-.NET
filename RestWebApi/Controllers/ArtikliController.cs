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
            if (dto.Kolicina < 0)
            {
                return BadRequest("Kolicina ne moze biti negativna.");
            }

            try
            {
                bool azurirano = await sender.Send(new AzurirajStanjeCommand
                {
                    Sifra = sifra,
                    Kolicina = dto.Kolicina
                });
                if (!azurirano)
                {
                    return NotFound($"Artikal sa sifrom {sifra} ne postoji.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return Problem(title: "Greska",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
