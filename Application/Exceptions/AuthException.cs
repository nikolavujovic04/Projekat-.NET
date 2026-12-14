namespace Application.Exceptions
{
    // Ista poruka i za pogresno korisnicko ime i za pogresnu lozinku,
    // da se ne bi otkrivalo koji korisnici postoje
    public class AuthException : Exception
    {
        public AuthException() : base("Prijava nije uspesna")
        {
        }
    }
}
