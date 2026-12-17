using SQLite;
using DentalCare.Mobile.Models;

namespace DentalCare.Mobile.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;
        private readonly string _dbPath;

        private readonly PasswordService _passwordService = new();

        private readonly SemaphoreSlim _initLock = new(1, 1);

        public DatabaseService(string dbPath)
        {
            _dbPath = dbPath;
        }

        // ==========================================
        // INICIJALIZACIJA BAZE
        // ==========================================

        public async Task InitAsync()
        {
            if (_db != null)
                return;

            await _initLock.WaitAsync();

            try
            {
                if (_db != null)
                    return;

                var connection = new SQLiteAsyncConnection(_dbPath);

                await connection.CreateTableAsync<Korisnik>();
                await connection.CreateTableAsync<Termin>();

                // Nadogradnja strukture postojece baze

                await MigrirajKorisnikeAsync(connection);

                // Hashiranje starih lozinki

                await MigrirajLozinkeAsync(connection);

                // Dodavanje pocetnih korisnika
                // samo ako je tabela prazna

                if (await connection.Table<Korisnik>().CountAsync() == 0)
                {
                    await SeedAsync(connection);
                }

                _db = connection;
            }
            finally
            {
                _initLock.Release();
            }
        }

        // ==========================================
        // MIGRACIJA STRUKTURE POSTOJECE BAZE
        // ==========================================

        private async Task MigrirajKorisnikeAsync(
            SQLiteAsyncConnection connection)
        {
            var columns = await connection.GetTableInfoAsync(
                nameof(Korisnik));

            if (!columns.Any(c =>
                c.Name == nameof(Korisnik.LozinkaHash)))
            {
                await connection.ExecuteAsync(
                    "ALTER TABLE Korisnik ADD COLUMN " +
                    "LozinkaHash TEXT NOT NULL DEFAULT ''");
            }

            if (!columns.Any(c =>
                c.Name == nameof(Korisnik.LozinkaSalt)))
            {
                await connection.ExecuteAsync(
                    "ALTER TABLE Korisnik ADD COLUMN " +
                    "LozinkaSalt TEXT NOT NULL DEFAULT ''");
            }

            if (!columns.Any(c =>
                c.Name == nameof(Korisnik.BrojNeuspjesnihPrijava)))
            {
                await connection.ExecuteAsync(
                    "ALTER TABLE Korisnik ADD COLUMN " +
                    "BrojNeuspjesnihPrijava INTEGER NOT NULL DEFAULT 0");
            }

            if (!columns.Any(c =>
                c.Name == nameof(Korisnik.ZakljucanDo)))
            {
                await connection.ExecuteAsync(
                    "ALTER TABLE Korisnik ADD COLUMN " +
                    "ZakljucanDo INTEGER NULL");
            }
        }

        // ==========================================
        // MIGRACIJA STARIH LOZINKI
        // ==========================================

        private async Task MigrirajLozinkeAsync(
            SQLiteAsyncConnection connection)
        {
            var korisnici = await connection
                .Table<Korisnik>()
                .ToListAsync();

            var zaMigraciju = korisnici
                .Where(k => !string.IsNullOrEmpty(k.Lozinka))
                .ToList();

            if (zaMigraciju.Count == 0)
                return;

            // Hashiranje izvan UI threada

            await Task.Run(() =>
            {
                foreach (var korisnik in zaMigraciju)
                {
                    if (string.IsNullOrEmpty(korisnik.LozinkaHash) ||
                        string.IsNullOrEmpty(korisnik.LozinkaSalt))
                    {
                        var rezultat =
                            _passwordService.HashirajLozinku(
                                korisnik.Lozinka);

                        korisnik.LozinkaHash = rezultat.Hash;
                        korisnik.LozinkaSalt = rezultat.Salt;
                    }

                    korisnik.Lozinka = string.Empty;
                }
            });

            // Sve promjene izvrsavamo unutar transakcije

            await connection.RunInTransactionAsync(db =>
            {
                foreach (var korisnik in zaMigraciju)
                {
                    if (db.Update(korisnik) != 1)
                    {
                        throw new InvalidOperationException(
                            "Migracija korisnika nije uspjela.");
                    }
                }
            });
        }

        // ==========================================
        // KREIRANJE TESTNOG KORISNIKA
        // ==========================================

        private Korisnik KreirajTestnogKorisnika(
            string imePrezime,
            string email,
            string telefon,
            string lozinka,
            string uloga,
            string statusLijecenja = "",
            string dijagnoza = "")
        {
            var rezultat =
                _passwordService.HashirajLozinku(lozinka);

            return new Korisnik
            {
                ImePrezime = imePrezime,
                Email = email,
                Telefon = telefon,

                Lozinka = string.Empty,
                LozinkaHash = rezultat.Hash,
                LozinkaSalt = rezultat.Salt,

                BrojNeuspjesnihPrijava = 0,
                ZakljucanDo = null,

                Uloga = uloga,
                StatusLijecenja = statusLijecenja,
                Dijagnoza = dijagnoza
            };
        }

        // ==========================================
        // POCETNI TESTNI PODACI
        // ==========================================

        private async Task SeedAsync(SQLiteAsyncConnection db)
        {
            var korisnici = await Task.Run(() =>
                new List<Korisnik>
                {
                    // STOMATOLOG

                    KreirajTestnogKorisnika(
                        imePrezime: "Dr. Ana Marija",
                        email: "anamarija",
                        telefon: "061111111",
                        lozinka: "anamarija",
                        uloga: "Stomatolog"
                    ),

                    // ZUBOTEHNICAR

                    KreirajTestnogKorisnika(
                        imePrezime: "Med. tehn. Ahmed",
                        email: "ahmed",
                        telefon: "062222222",
                        lozinka: "ahmedahmed",
                        uloga: "Zubotehnicar"
                    ),

                    // PACIJENTI

                    KreirajTestnogKorisnika(
                        imePrezime: "Emir Emirović",
                        email: "emir",
                        telefon: "063333333",
                        lozinka: "emiremir",
                        uloga: "Pacijent",
                        statusLijecenja: "Zavrsen",
                        dijagnoza:
                            "Zub 6 izvađen, implant na zubu 4."
                    ),

                    KreirajTestnogKorisnika(
                        imePrezime: "Amina Amić",
                        email: "amina",
                        telefon: "064444444",
                        lozinka: "aminaamina",
                        uloga: "Pacijent",
                        statusLijecenja: "U procesu",
                        dijagnoza:
                            "Zub 7 – lijek postavljen, čeka kontrolu."
                    )
                });

            // Transakcija sprecava djelimicno dodavanje
            // pocetnih korisnika u slucaju greske

            await db.RunInTransactionAsync(connection =>
            {
                foreach (var korisnik in korisnici)
                {
                    connection.Insert(korisnik);
                }
            });
        }

        // ==========================================
        // METODE ZA KORISNIKE
        // ==========================================

        public async Task<Korisnik?> KorisnikPoEmailAsync(
            string email)
            => await _db!.Table<Korisnik>()
                .Where(k => k.Email == email)
                .FirstOrDefaultAsync();

        public async Task<Korisnik?> KorisnikPoIdAsync(int id)
            => await _db!.Table<Korisnik>()
                .Where(k => k.Id == id)
                .FirstOrDefaultAsync();

        public async Task<int> DodajKorisnikaAsync(
            Korisnik korisnik)
            => await _db!.InsertAsync(korisnik);

        public async Task<int> AzurirajKorisnikaAsync(
            Korisnik korisnik)
            => await _db!.UpdateAsync(korisnik);

        public async Task<int> ObrisiKorisnikaAsync(
            Korisnik korisnik)
            => await _db!.DeleteAsync(korisnik);

        public async Task<List<Korisnik>> SviKorisniciAsync()
            => await _db!.Table<Korisnik>()
                .ToListAsync();

        public async Task<List<Korisnik>> SviPacijentiAsync()
            => await _db!.Table<Korisnik>()
                .Where(k => k.Uloga == "Pacijent")
                .ToListAsync();

        // ==========================================
        // METODE ZA TERMINE
        // ==========================================

        public async Task<List<Termin>> SviTerminiAsync()
            => await _db!.Table<Termin>()
                .OrderBy(t => t.DatumVrijeme)
                .ToListAsync();

        public async Task<List<Termin>> TerminiPacijentaAsync(
            int pacijentId)
            => await _db!.Table<Termin>()
                .Where(t => t.PacijentId == pacijentId)
                .OrderBy(t => t.DatumVrijeme)
                .ToListAsync();

        public async Task<int> DodajTerminAsync(Termin termin)
            => await _db!.InsertAsync(termin);

        public async Task<int> AzurirajTerminAsync(Termin termin)
            => await _db!.UpdateAsync(termin);

        public async Task<int> ObrisiTerminAsync(Termin termin)
            => await _db!.DeleteAsync(termin);
    }
}