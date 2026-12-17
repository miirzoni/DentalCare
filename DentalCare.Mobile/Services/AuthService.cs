
using DentalCare.Mobile.Models;

namespace DentalCare.Mobile.Services
{
    public class AuthService
    {
        private readonly DatabaseService _db;
        private readonly PasswordService _passwordService;

        public Korisnik? TrenutniKorisnik { get; private set; }

        private const int MaksimalnoPokusaja = 5;
        private static readonly TimeSpan TrajanjeZakljucavanja =
            TimeSpan.FromMinutes(5);

        public AuthService(
            DatabaseService db,
            PasswordService passwordService)
        {
            _db = db;
            _passwordService = passwordService;
        }

        // ==========================================
        // PRIJAVA KORISNIKA
        // ==========================================

        public async Task<string?> PrijaviAsync(
            string email,
            string lozinka)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(lozinka))
            {
                return "Unesite korisničko ime i lozinku.";
            }

            email = email.Trim();

            var korisnik = await _db.KorisnikPoEmailAsync(email);

            if (korisnik == null)
                return "Pogrešno korisničko ime ili lozinka.";

            // Provjera zaključavanja računa
            if (korisnik.ZakljucanDo.HasValue)
            {
                if (korisnik.ZakljucanDo.Value > DateTime.UtcNow)
                {
                    var preostalo = korisnik.ZakljucanDo.Value
                        - DateTime.UtcNow;

                    int minute = Math.Max(
                        1,
                        (int)Math.Ceiling(preostalo.TotalMinutes));

                    return $"Račun je privremeno zaključan. " +
                           $"Pokušajte ponovo za {minute} min.";
                }

                // Isteklo je zaključavanje
                korisnik.ZakljucanDo = null;
                korisnik.BrojNeuspjesnihPrijava = 0;

                await _db.AzurirajKorisnikaAsync(korisnik);
            }

            bool ispravnaLozinka = false;

            // ======================================
            // PROVJERA HASHIRANE LOZINKE
            // ======================================

            if (!string.IsNullOrEmpty(korisnik.LozinkaHash) &&
                !string.IsNullOrEmpty(korisnik.LozinkaSalt))
            {
                ispravnaLozinka = _passwordService.ProvjeriLozinku(
                    lozinka,
                    korisnik.LozinkaHash,
                    korisnik.LozinkaSalt);
            }
            // ======================================
            // STARA LOZINKA - AUTOMATSKA MIGRACIJA
            // ======================================
            else if (!string.IsNullOrEmpty(korisnik.Lozinka))
            {
                if (string.Equals(
                    lozinka,
                    korisnik.Lozinka,
                    StringComparison.Ordinal))
                {
                    ispravnaLozinka = true;

                    // Kreiranje sigurnog hash-a
                    var rezultat = _passwordService.HashirajLozinku(
                        lozinka);

                    korisnik.LozinkaHash = rezultat.Hash;
                    korisnik.LozinkaSalt = rezultat.Salt;

                    // Brisanje stare obične lozinke
                    korisnik.Lozinka = string.Empty;
                }
            }

            // ======================================
            // POGREŠNA LOZINKA
            // ======================================

            if (!ispravnaLozinka)
            {
                korisnik.BrojNeuspjesnihPrijava++;

                if (korisnik.BrojNeuspjesnihPrijava >= MaksimalnoPokusaja)
                {
                    korisnik.ZakljucanDo =
                        DateTime.UtcNow.Add(TrajanjeZakljucavanja);

                    await _db.AzurirajKorisnikaAsync(korisnik);

                    return "Previše neuspješnih pokušaja. " +
                           "Račun je zaključan na 5 minuta.";
                }

                await _db.AzurirajKorisnikaAsync(korisnik);

                int preostalo = MaksimalnoPokusaja -
                                korisnik.BrojNeuspjesnihPrijava;

                return $"Pogrešno korisničko ime ili lozinka. " +
                       $"Preostalo pokušaja: {preostalo}.";
            }

            // ======================================
            // USPJEŠNA PROVJERA LOZINKE
            // ======================================

            korisnik.BrojNeuspjesnihPrijava = 0;
            korisnik.ZakljucanDo = null;

            await _db.AzurirajKorisnikaAsync(korisnik);

            // Provjera odobrenja pacijenta
            if (korisnik.Uloga == "Pacijent" &&
                korisnik.StatusLijecenja == "Ceka")
            {
                return "Vaš nalog još nije odobren od strane " +
                       "ordinacije. Molimo sačekajte.";
            }

            TrenutniKorisnik = korisnik;

            return null;
        }

        // ==========================================
        // ODJAVA KORISNIKA
        // ==========================================

        public void Odjavi()
        {
            TrenutniKorisnik = null;
        }
    }
}
