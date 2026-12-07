using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Artikli.Commands
{
    public class AzurirajStanjeCommand : IRequest
    {
        public string Sifra { get; set; }
        public int PopisId { get; set; }
        public int Kolicina { get; set; }
    }

    public class AzurirajStanjeCommandValidator : AbstractValidator<AzurirajStanjeCommand>
    {
        public AzurirajStanjeCommandValidator()
        {
            RuleFor(x => x.Sifra)
                .NotEmpty().WithMessage("Sifra artikla je obavezna")
                .MaximumLength(50).WithMessage("Sifra moze imati najvise 50 karaktera");
            RuleFor(x => x.PopisId)
                .GreaterThan(0).WithMessage("Popis mora biti naveden");
            RuleFor(x => x.Kolicina)
                .GreaterThanOrEqualTo(0).WithMessage("Kolicina ne moze biti negativna");
        }
    }

    public class AzurirajStanjeCommandHandler : IRequestHandler<AzurirajStanjeCommand>
    {
        private readonly MagacinContext context;
        private readonly IValidator<AzurirajStanjeCommand> validator;

        public AzurirajStanjeCommandHandler(MagacinContext context, IValidator<AzurirajStanjeCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task Handle(AzurirajStanjeCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            if (!await context.Popisi.AnyAsync(p => p.Id == request.PopisId))
            {
                throw new NotFoundException($"Popis {request.PopisId} ne postoji.");
            }

            // Artikal trazimo po sifri (bar-kodu), ne po Id-ju
            var artikal = await context.Artikli.SingleOrDefaultAsync(a => a.Sifra == request.Sifra);
            if (artikal == null)
            {
                throw new NotFoundException($"Artikal sa sifrom {request.Sifra} ne postoji.");
            }

            // Ako je artikal vec skeniran u ovom popisu, samo ispravljamo izbrojanu kolicinu
            // (PUT ponovljen sa istim podacima daje isti rezultat)
            var stavka = await context.Set<StavkaPopisa>().FindAsync(request.PopisId, artikal.Id);
            if (stavka == null)
            {
                context.Set<StavkaPopisa>().Add(new StavkaPopisa
                {
                    PopisId = request.PopisId,
                    ArtikalId = artikal.Id,
                    PrethodnoStanje = artikal.StanjeNaLageru,
                    IzbrojanaKolicina = request.Kolicina
                });
            }
            else
            {
                stavka.IzbrojanaKolicina = request.Kolicina;
            }

            artikal.StanjeNaLageru = request.Kolicina;

            // Jedna stavka = jedan poziv SaveChanges
            await context.SaveChangesAsync();
        }
    }
}
