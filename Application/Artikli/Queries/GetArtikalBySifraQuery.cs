using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Artikli.Queries
{
    public class GetArtikalBySifraQuery : IRequest<ArtikalDetaljiDto?>
    {
        public string Sifra { get; set; }
    }

    public class GetArtikalBySifraQueryHandler : IRequestHandler<GetArtikalBySifraQuery, ArtikalDetaljiDto?>
    {
        private readonly MagacinContext context;

        public GetArtikalBySifraQueryHandler(MagacinContext context)
        {
            this.context = context;
        }

        public async Task<ArtikalDetaljiDto?> Handle(GetArtikalBySifraQuery request, CancellationToken cancellationToken)
        {
            var a = await context.Artikli
                .Where(x => x.Sifra == request.Sifra)
                .Select(x => new ArtikalDetaljiDto(x.Id, x.Sifra, x.Naziv, x.StanjeNaLageru, x.Kategorija.Naziv))
                .SingleOrDefaultAsync();

            return a;
        }
    }
}
