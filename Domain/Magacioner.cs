using Microsoft.AspNetCore.Identity;

namespace Domain
{
    // Korisnik sistema (kao Employee na vezbama). Korisnicko ime, lozinku (hes),
    // email i role vec ima IdentityUser, a mi dodajemo samo ime i prezime.
    public class Magacioner : IdentityUser
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
    }
}
