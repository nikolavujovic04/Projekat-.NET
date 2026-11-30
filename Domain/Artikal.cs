namespace Domain
{
    public class Artikal
    {
        public int Id { get; set; }

        // Bar-kod artikla (npr. EAN-13). Po njemu citac salje popis, pa je jedinstven.
        public string Sifra { get; set; } = string.Empty;

        public string Naziv { get; set; } = string.Empty;

        // Trenutna kolicina na lageru (u komadima), ne sme biti negativna.
        public int StanjeNaLageru { get; set; }
    }
}
