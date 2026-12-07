using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Artikli.Commands
{
    public class UnesiPopisCommand : IRequest
    {
        public int PopisId { get; set; }

        public List<Stavka>? Stavke { get; set; }

        public class Stavka
        {
            public string Sifra { get; set; }
            public int Kolicina { get; set; }
        }
    }

    public class UnesiPopisCommandValidator : AbstractValidator<UnesiPopisCommand>
    {
        public UnesiPopisCommandValidator()
        {
            RuleFor(x => x.PopisId)
                .GreaterThan(0).WithMessage("Popis mora biti naveden");

            RuleFor(x => x.Stavke)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Stavke moraju biti prosledjene!")
                .NotEmpty().WithMessage("Popis mora imati bar jednu stavku!")
                .Must(x => x.All(s => !string.IsNullOrWhiteSpace(s.Sifra))).WithMessage("Sifra artikla je obavezna za svaku stavku!")
                .Must(x => x.All(s => s.Kolicina >= 0)).WithMessage("Kolicina ne moze biti negativna!")
                .Must(x =>
                {
                    int brojStavki = x.Count;
                    int brojRazlicitihSifri = x.DistinctBy(s => s.Sifra)
                    .Count();
                    return brojStavki == brojRazlicitihSifri;
                }).WithMessage("Isti artikal ne sme biti dva puta u popisu!");
        }
    }

    public class UnesiPopisCommandHandler : IRequestHandler<UnesiPopisCommand>
    {
        private readonly MagacinContext context;
        private readonly IValidator<UnesiPopisCommand> validator;

        public UnesiPopisCommandHandler(MagacinContext context, IValidator<UnesiPopisCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task Handle(UnesiPopisCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            if (!await context.Popisi.AnyAsync(p => p.Id == request.PopisId))
            {
                throw new NotFoundException($"Popis {request.PopisId} ne postoji.");
            }

            var sifre = request.Stavke.Select(s => s.Sifra).ToList();

            // 1. upit: svi artikli iz liste odjednom (WHERE Sifra IN (...)), umesto upita po stavci.
            // Recnik (sifra -> artikal) sluzi da u petlji artikal nadjemo u memoriji, bez baze.
            var artikli = await context.Artikli
                .Where(a => sifre.Contains(a.Sifra))
                .ToDictionaryAsync(a => a.Sifra);

            // Sve-ili-nista: ako i jedna sifra ne postoji, ne upisujemo nista
            var nepostojeceSifre = sifre.Where(s => !artikli.ContainsKey(s)).ToList();
            if (nepostojeceSifre.Count > 0)
            {
                throw new NotFoundException($"Artikli sa siframa {string.Join(", ", nepostojeceSifre)} ne postoje. Popis nije upisan.");
            }

            // 2. upit: stavke koje vec postoje u ovom popisu (ArtikalId -> stavka)
            var postojeceStavke = await context.Set<StavkaPopisa>()
                .Where(sp => sp.PopisId == request.PopisId)
                .ToDictionaryAsync(sp => sp.ArtikalId);

            foreach (var s in request.Stavke)
            {
                var artikal = artikli[s.Sifra];

                // Isto kao kod PUT-a: ako je artikal vec skeniran u ovom popisu, ispravljamo kolicinu
                if (!postojeceStavke.TryGetValue(artikal.Id, out var stavka))
                {
                    context.Set<StavkaPopisa>().Add(new StavkaPopisa
                    {
                        PopisId = request.PopisId,
                        ArtikalId = artikal.Id,
                        PrethodnoStanje = artikal.StanjeNaLageru,
                        IzbrojanaKolicina = s.Kolicina
                    });
                }
                else
                {
                    stavka.IzbrojanaKolicina = s.Kolicina;
                }

                artikal.StanjeNaLageru = s.Kolicina;
            }

            // Cela lista = jedan poziv SaveChanges (jedna transakcija)
            await context.SaveChangesAsync();
        }
    }
}
