using SQLite;
using DentalCare.Mobile.Models;

namespace DentalCare.Mobile.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;
        private readonly string _dbPath;

        public DatabaseService(string dbPath)
        {
            _dbPath = dbPath;
        }

        public async Task InitAsync()
        {
            if (_db != null) return;

            _db = new SQLiteAsyncConnection(_dbPath);
            await _db.CreateTableAsync<Korisnik>();
            await _db.CreateTableAsync<Termin>();

            // Seed – ako je baza prazna, dodaj početne podatke
            if (await _db.Table<Korisnik>().CountAsync() == 0)
            {
                await SeedAsync();
            }
        }

        private async Task SeedAsync()
        {
            // --- ADMINI ---
            await _db!.InsertAsync(new Korisnik
            {
                ImePrezime = "Dr. Ana Marija",
                Email = "anamarija",
                Telefon = "061111111",
                Lozinka = "anamarija",
                Uloga = "Stomatolog",
                StatusLijecenja = "",
                Dijagnoza = ""
            });
            await _db.InsertAsync(new Korisnik
            {
                ImePrezime = "Med. tehn. Ahmed",
                Email = "ahmed",
                Telefon = "062222222",
                Lozinka = "ahmedahmed",
                Uloga = "Zubotehnicar",
                StatusLijecenja = "",
                Dijagnoza = ""
            });

            // --- PACIJENTI ---
            await _db.InsertAsync(new Korisnik
            {
                ImePrezime = "Emir Emirović",
                Email = "emir",
                Telefon = "063333333",
                Lozinka = "emiremir",
                Uloga = "Pacijent",
                StatusLijecenja = "Zavrsen",
                Dijagnoza = "Zub 6 izvađen, implant na zubu 4."
            });

            await _db.InsertAsync(new Korisnik
            {
                ImePrezime = "Amina Amić",
                Email = "amina",
                Telefon = "064444444",
                Lozinka = "aminaamina",
                Uloga = "Pacijent",
                StatusLijecenja = "U procesu",
                Dijagnoza = "Zub 7 – lijek postavljen, čeka kontrolu."
            });
        }

        // --- METODE ZA KORISNIKE ---
        public async Task<Korisnik?> KorisnikPoEmailAsync(string email)
            => await _db!.Table<Korisnik>().Where(k => k.Email == email).FirstOrDefaultAsync();

        public async Task<Korisnik?> KorisnikPoIdAsync(int id)
            => await _db!.Table<Korisnik>().Where(k => k.Id == id).FirstOrDefaultAsync();

        public async Task<int> DodajKorisnikaAsync(Korisnik korisnik)
            => await _db!.InsertAsync(korisnik);

        public async Task<int> AzurirajKorisnikaAsync(Korisnik korisnik)
            => await _db!.UpdateAsync(korisnik);

        public async Task<int> ObrisiKorisnikaAsync(Korisnik korisnik)
            => await _db!.DeleteAsync(korisnik);

        public async Task<List<Korisnik>> SviKorisniciAsync()
            => await _db!.Table<Korisnik>().ToListAsync();

        public async Task<List<Korisnik>> SviPacijentiAsync()
            => await _db!.Table<Korisnik>().Where(k => k.Uloga == "Pacijent").ToListAsync();

        // --- METODE ZA TERMINE ---
        public async Task<List<Termin>> SviTerminiAsync()
            => await _db!.Table<Termin>().OrderBy(t => t.DatumVrijeme).ToListAsync();

        public async Task<List<Termin>> TerminiPacijentaAsync(int pacijentId)
            => await _db!.Table<Termin>().Where(t => t.PacijentId == pacijentId).OrderBy(t => t.DatumVrijeme).ToListAsync();

        public async Task<int> DodajTerminAsync(Termin termin)
            => await _db!.InsertAsync(termin);

        public async Task<int> AzurirajTerminAsync(Termin termin)
            => await _db!.UpdateAsync(termin);

        // DODANO: Brisanje termina
        public async Task<int> ObrisiTerminAsync(Termin termin)
            => await _db!.DeleteAsync(termin);
    }
}