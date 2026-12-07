namespace Domain
{
    public class Popis
    {
        public int Id { get; set; }
        public DateTime Datum { get; set; }

        public List<StavkaPopisa> Stavke { get; set; } = [];
        public List<Artikal> Artikli { get; set; } = [];
    }
}
