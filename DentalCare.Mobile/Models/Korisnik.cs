
using SQLite;

namespace DentalCare.Mobile.Models
{
    public class Korisnik
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string ImePrezime { get; set; } = string.Empty;

        [NotNull]
        public string Email { get; set; } = string.Empty;

        public string Telefon { get; set; } = string.Empty;

        // Privremeno zadržano radi migracije postojećih korisnika.
        // Nakon migracije mora ostati prazno.
        public string Lozinka { get; set; } = string.Empty;

        // Sigurno čuvanje lozinke
        public string LozinkaHash { get; set; } = string.Empty;

        public string LozinkaSalt { get; set; } = string.Empty;

        // Zaštita od ponovljenih neuspješnih prijava
        public int BrojNeuspjesnihPrijava { get; set; } = 0;

        public DateTime? ZakljucanDo { get; set; }

        public string Uloga { get; set; } = "Pacijent";

        public string StatusLijecenja { get; set; } = "Ceka";

        public string Dijagnoza { get; set; } = string.Empty;
    }
}
