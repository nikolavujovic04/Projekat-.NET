using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Kategorije.Commands
{
    public class KreirajKategorijuCommand : IRequest<int>
    {
        public string Naziv { get; set; }
    }

    public class KreirajKategorijuCommandValidator : AbstractValidator<KreirajKategorijuCommand>
    {
        public KreirajKategorijuCommandValidator()
        {
            RuleFor(x => x.Naziv)
                .NotEmpty().WithMessage("Naziv kategorije je obavezan")
                .MaximumLength(100).WithMessage("Naziv moze imati najvise 100 karaktera");
        }
    }

    public class KreirajKategorijuCommandHandler : IRequestHandler<KreirajKategorijuCommand, int>
    {
        private readonly MagacinContext context;
        private readonly IValidator<KreirajKategorijuCommand> validator;

        public KreirajKategorijuCommandHandler(MagacinContext context, IValidator<KreirajKategorijuCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task<int> Handle(KreirajKategorijuCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            // Naziv je jedinstven (unique indeks), pa proveravamo pre upisa
            // da korisnik dobije jasnu poruku umesto greske iz baze
            if (await context.Kategorije.AnyAsync(k => k.Naziv == request.Naziv))
            {
                throw new KategorijaVecPostojiException(request.Naziv);
            }

            var kategorija = new Kategorija
            {
                Naziv = request.Naziv
            };
            context.Kategorije.Add(kategorija);
            await context.SaveChangesAsync();

            return kategorija.Id;
        }
    }
}
