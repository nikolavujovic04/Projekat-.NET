using Domain;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Popisi.Queries
{
    public class GetPopisByIdQuery : IRequest<PopisDto?>
    {
        public int PopisId { get; set; }
    }

    public class GetPopisByIdQueryHandler : IRequestHandler<GetPopisByIdQuery, PopisDto?>
    {
        private readonly MagacinContext context;

        public GetPopisByIdQueryHandler(MagacinContext context)
        {
            this.context = context;
        }

        public async Task<PopisDto?> Handle(GetPopisByIdQuery request, CancellationToken cancellationToken)
        {
            var popis = await context.Popisi.FindAsync(request.PopisId);
            if (popis == null)
            {
                return null;
            }

            // Razlika = izbrojano - prethodno stanje (manjak je negativan, visak pozitivan)
            var stavke = await context.Set<StavkaPopisa>()
                .Where(sp => sp.PopisId == popis.Id)
                .Select(sp => new PopisStavkaDto(
                    sp.Artikal.Sifra,
                    sp.Artikal.Naziv,
                    sp.PrethodnoStanje,
                    sp.IzbrojanaKolicina,
                    sp.IzbrojanaKolicina - sp.PrethodnoStanje))
                .ToListAsync();

            return new PopisDto(popis.Id, popis.Datum, stavke);
        }
    }
}
