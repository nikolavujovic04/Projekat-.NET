namespace Application.Artikli
{
    public record AzurirajStanjeDto(int PopisId, int Kolicina);

    public record ArtikalDetaljiDto(int Id, string Sifra, string Naziv, int StanjeNaLageru, string Kategorija);

    public record ArtikalListItemDto(string Sifra, string Naziv, int StanjeNaLageru);
}
