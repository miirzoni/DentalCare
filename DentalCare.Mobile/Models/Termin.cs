using SQLite;

namespace DentalCare.Mobile.Models
{
    public class Termin
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int StomatologId { get; set; }
        public int? PacijentId { get; set; }

        public DateTime DatumVrijeme { get; set; }
        public string Status { get; set; } = "Slobodan";
        public string Napomena { get; set; } = string.Empty;
        public string Dijagnoza { get; set; } = string.Empty;

        // DODANO: samo za prikaz, ne čuva se u bazi
        [Ignore]
        public string ImePacijenta { get; set; } = string.Empty;
    }
}