using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Kategorije.Queries
{
    public class GetKategorijeQuery : IRequest<List<KategorijaDto>>
    {
    }

    public class GetKategorijeQueryHandler : IRequestHandler<GetKategorijeQuery, List<KategorijaDto>>
    {
        private readonly MagacinContext context;

        public GetKategorijeQueryHandler(MagacinContext context)
        {
            this.context = context;
        }

        public async Task<List<KategorijaDto>> Handle(GetKategorijeQuery request, CancellationToken cancellationToken)
        {
            return await context.Kategorije
                .Select(x => new KategorijaDto(x.Id, x.Naziv, x.Artikli.Count))
                .ToListAsync();
        }
    }
}
