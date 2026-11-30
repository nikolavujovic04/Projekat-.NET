using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Artikli.Commands
{
    public class AzurirajStanjeCommand : IRequest<bool>
    {
        public string Sifra { get; set; }
        public int Kolicina { get; set; }
    }

    public class AzurirajStanjeCommandHandler : IRequestHandler<AzurirajStanjeCommand, bool>
    {
        private readonly MagacinContext context;

        public AzurirajStanjeCommandHandler(MagacinContext context)
        {
            this.context = context;
        }

        public async Task<bool> Handle(AzurirajStanjeCommand request, CancellationToken cancellationToken)
        {
            // Artikal trazimo po sifri (bar-kodu), ne po Id-ju
            var artikal = await context.Artikli.SingleOrDefaultAsync(a => a.Sifra == request.Sifra);
            if (artikal == null)
            {
                return false;
            }

            artikal.StanjeNaLageru = request.Kolicina;

            // Jedna stavka = jedan poziv SaveChanges
            await context.SaveChangesAsync();
            return true;
        }
    }
}
