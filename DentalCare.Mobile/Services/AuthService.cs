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

        public async Task<bool> PrijaviAsync(string email, string lozinka)
        {
            var korisnik = await _db.KorisnikPoEmailAsync(email);
            if (korisnik == null || korisnik.Lozinka != lozinka)
                return false;

            TrenutniKorisnik = korisnik;
            return true;
        }

        public void Odjavi() => TrenutniKorisnik = null;
    }
}