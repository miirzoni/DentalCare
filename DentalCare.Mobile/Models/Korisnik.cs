using SQLite;

namespace DentalCare.Mobile.Models
{
    public class Korisnik
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string ImePrezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public string Uloga { get; set; } = "Pacijent";

        public string StatusLijecenja { get; set; } = "Ceka";
        public string Dijagnoza { get; set; } = string.Empty;
    }
}