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

            // Sve-ili-nista: sifre koje ne postoje skupljamo, pa ako ih ima ne upisujemo nista
            var nepostojeceSifre = new List<string>();

            foreach (var s in request.Stavke)
            {
                var artikal = await context.Artikli.SingleOrDefaultAsync(a => a.Sifra == s.Sifra);
                if (artikal == null)
                {
                    nepostojeceSifre.Add(s.Sifra);
                    continue;
                }

                // Isto kao kod PUT-a: ako je artikal vec skeniran u ovom popisu, ispravljamo kolicinu
                var stavka = await context.Set<StavkaPopisa>().FindAsync(request.PopisId, artikal.Id);
                if (stavka == null)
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

            if (nepostojeceSifre.Count > 0)
            {
                // Izmene su samo u memoriji (SaveChanges nije pozvan), pa se u bazu ne upisuje nista
                throw new NotFoundException($"Artikli sa siframa {string.Join(", ", nepostojeceSifre)} ne postoje. Popis nije upisan.");
            }

            // Cela lista = jedan poziv SaveChanges (jedna transakcija)
            await context.SaveChangesAsync();
        }
    }
}
