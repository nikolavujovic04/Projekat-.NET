using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Artikli.Queries
{
    public class SearchArtikliQuery : IRequest<List<ArtikalListItemDto>>
    {
        public string? Naziv { get; set; }
        public int? KategorijaId { get; set; }
    }

    public class SearchArtikliQueryHandler : IRequestHandler<SearchArtikliQuery, List<ArtikalListItemDto>>
    {
        private readonly MagacinContext context;

        public SearchArtikliQueryHandler(MagacinContext context)
        {
            this.context = context;
        }

        public async Task<List<ArtikalListItemDto>> Handle(SearchArtikliQuery request, CancellationToken cancellationToken)
        {
            var query = context.Artikli.AsQueryable();

            bool hasNaziv = !string.IsNullOrWhiteSpace(request.Naziv);
            bool hasKategorija = request.KategorijaId.HasValue;

            // Oba filtra se primenjuju zajedno (naziv I kategorija)
            if (hasNaziv)
            {
                query = query.Where(x => x.Naziv.Contains(request.Naziv!));
            }
            if (hasKategorija)
            {
                query = query.Where(x => x.KategorijaId == request.KategorijaId!.Value);
            }

            return await query.Select(x => new ArtikalListItemDto(x.Sifra, x.Naziv, x.StanjeNaLageru))
                .ToListAsync();
        }
    }
}
