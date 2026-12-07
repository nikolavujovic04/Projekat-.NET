using Domain;
using Infrastructure;
using MediatR;

namespace Application.Popisi.Commands
{
    public class KreirajPopisCommand : IRequest<int>
    {
    }

    public class KreirajPopisCommandHandler : IRequestHandler<KreirajPopisCommand, int>
    {
        private readonly MagacinContext context;

        public KreirajPopisCommandHandler(MagacinContext context)
        {
            this.context = context;
        }

        public async Task<int> Handle(KreirajPopisCommand request, CancellationToken cancellationToken)
        {
            var popis = new Popis
            {
                Datum = DateTime.Now
            };
            context.Popisi.Add(popis);
            await context.SaveChangesAsync();

            // Klijent ovaj Id salje uz svaku stavku (PUT api/artikli/{sifra}/stanje)
            return popis.Id;
        }
    }
}
