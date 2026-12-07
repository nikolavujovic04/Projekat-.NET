namespace Domain
{
    public class StavkaPopisa
    {
        public int PopisId { get; set; }
        public Popis Popis { get; set; }
        public int ArtikalId { get; set; }
        public Artikal Artikal { get; set; }
        public int IzbrojanaKolicina { get; set; }
        public int PrethodnoStanje { get; set; }
    }
}
