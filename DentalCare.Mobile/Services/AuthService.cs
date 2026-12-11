using DentalCare.Mobile.Models;

namespace DentalCare.Mobile.Services
{
    public class AuthService
    {
        private readonly DatabaseService _db;
        public Korisnik? TrenutniKorisnik { get; private set; }

        public AuthService(DatabaseService db)
        {
            _db = db;
        }

        // Promijenjena metoda da vraća string (poruku) umjesto samo bool
        public async Task<string?> PrijaviAsync(string email, string lozinka)
        {
            var korisnik = await _db.KorisnikPoEmailAsync(email);

            if (korisnik == null || korisnik.Lozinka != lozinka)
                return "Pogrešno korisničko ime ili lozinka.";

            // Provjera da li je pacijent odobren
            if (korisnik.Uloga == "Pacijent" && korisnik.StatusLijecenja == "Ceka")
                return "Vaš nalog još nije odobren od strane ordinacije. Molimo sačekajte.";

            TrenutniKorisnik = korisnik;
            return null; // null znači da je prijava uspješna
        }

        public void Odjavi() => TrenutniKorisnik = null;
    }
}