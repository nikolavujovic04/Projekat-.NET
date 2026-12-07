namespace Application.Popisi
{
    public record PopisDto(int Id, DateTime Datum, List<PopisStavkaDto> Stavke);
    public record PopisStavkaDto(string Sifra, string Naziv, int PrethodnoStanje, int IzbrojanaKolicina, int Razlika);
}
