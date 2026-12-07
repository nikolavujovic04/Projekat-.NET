namespace Application.Exceptions
{
    public class KategorijaVecPostojiException : Exception
    {
        public KategorijaVecPostojiException(string naziv) : base($"Kategorija sa nazivom {naziv} vec postoji!")
        {
        }
    }
}
