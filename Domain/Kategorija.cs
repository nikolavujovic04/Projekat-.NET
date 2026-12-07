namespace Domain
{
    public class Kategorija
    {
        public int Id { get; set; }
        public string Naziv { get; set; }

        public List<Artikal> Artikli { get; set; }
    }
}
