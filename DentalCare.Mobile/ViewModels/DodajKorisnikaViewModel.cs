using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class DodajKorisnikaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly PasswordService _passwordService;
        private readonly AuthService _auth;

        private bool _cuvanjeUToku;

        public DodajKorisnikaViewModel(
            DatabaseService db,
            PasswordService passwordService,
            AuthService auth)
        {
            _db = db;
            _passwordService = passwordService;
            _auth = auth;

            SacuvajCommand = new Command(
                async () => await Sacuvaj());

            OdaberiUloguCommand = new Command<string>(
                uloga =>
                {
                    if (!MozeUredjivati)
                        return;

                    if (Uloge.Contains(uloga))
                        OdabranaUloga = uloga;
                });
        }

        // ==========================================
        // KONTROLA PRISTUPA
        // ==========================================

        public bool JeAdmin =>
            _auth.TrenutniKorisnik?.Uloga == "Stomatolog" ||
            _auth.TrenutniKorisnik?.Uloga == "Zubotehnicar";

        // ==========================================
        // LICNI PODACI
        // ==========================================

        private string _imePrezime = string.Empty;

        public string ImePrezime
        {
            get => _imePrezime;
            set
            {
                _imePrezime = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        private string _email = string.Empty;

        public string Email
        {
            get => _email;
            set
            {
                _email = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        private string _telefon = string.Empty;

        public string Telefon
        {
            get => _telefon;
            set
            {
                _telefon = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        // ==========================================
        // LOZINKA
        // ==========================================

        private string _lozinka = string.Empty;

        public string Lozinka
        {
            get => _lozinka;
            set
            {
                _lozinka = value ?? string.Empty;

                OnPropertyChanged();

                OnPropertyChanged(
                    nameof(LozinkaIspravneDuzine));
            }
        }

        public bool LozinkaIspravneDuzine =>
            Lozinka.Length >= 8 &&
            !string.IsNullOrWhiteSpace(Lozinka);

        // ==========================================
        // KORISNICKE ULOGE
        // ==========================================

        public string[] Uloge { get; } =
        {
            "Stomatolog",
            "Zubotehnicar",
            "Pacijent"
        };

        private string _odabranaUloga = "Pacijent";

        public string OdabranaUloga
        {
            get => _odabranaUloga;
            set
            {
                if (_odabranaUloga == value)
                    return;

                _odabranaUloga = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(OdabranPacijent));
                OnPropertyChanged(nameof(OdabranStomatolog));
                OnPropertyChanged(nameof(OdabranZubotehnicar));
                OnPropertyChanged(nameof(OdabranaAdminUloga));
            }
        }

        public bool OdabranPacijent =>
            OdabranaUloga == "Pacijent";

        public bool OdabranStomatolog =>
            OdabranaUloga == "Stomatolog";

        public bool OdabranZubotehnicar =>
            OdabranaUloga == "Zubotehnicar";

        public bool OdabranaAdminUloga =>
            OdabranStomatolog || OdabranZubotehnicar;

        // ==========================================
        // STANJE OBRADE
        // ==========================================

        public bool CuvanjeUToku
        {
            get => _cuvanjeUToku;
            private set
            {
                _cuvanjeUToku = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(MozeUredjivati));
                OnPropertyChanged(nameof(MozeOdustati));
                OnPropertyChanged(nameof(TekstDugmeta));
            }
        }

        public bool MozeUredjivati =>
            JeAdmin && !CuvanjeUToku;

        public bool MozeOdustati =>
            !CuvanjeUToku;

        public string TekstDugmeta =>
            CuvanjeUToku
                ? "Čuvanje korisnika..."
                : "Sačuvaj korisnika";

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand SacuvajCommand { get; }

        public ICommand OdaberiUloguCommand { get; }

        // ==========================================
        // INICIJALIZACIJA
        // ==========================================

        public void Inicijalizuj()
        {
            OnPropertyChanged(nameof(JeAdmin));
            OnPropertyChanged(nameof(MozeUredjivati));
            OnPropertyChanged(nameof(MozeOdustati));
        }

        // ==========================================
        // CUVANJE KORISNIKA
        // ==========================================

        private async Task Sacuvaj()
        {
            if (!MozeUredjivati)
                return;

            var trenutniKorisnik =
                _auth.TrenutniKorisnik;

            if (trenutniKorisnik == null)
                return;

            CuvanjeUToku = true;

            bool korisnikDodan = false;

            try
            {
                string ime = ImePrezime.Trim();
                string email = Email.Trim();
                string telefon = Telefon.Trim();
                string lozinka = Lozinka;
                string uloga = OdabranaUloga;

                // OBAVEZNA POLJA

                if (string.IsNullOrWhiteSpace(ime) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(lozinka))
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Popunite ime, email i lozinku.");

                    return;
                }

                // VALIDACIJA LOZINKE

                if (lozinka.Length < 8)
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Lozinka mora sadržavati najmanje 8 znakova.");

                    return;
                }

                // VALIDACIJA ULOGE

                if (!Uloge.Contains(uloga))
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Odaberite ispravnu korisničku ulogu.");

                    return;
                }

                // PROVJERA POSTOJECEG KORISNIKA

                var postojeci =
                    await _db.KorisnikPoEmailAsync(email);

                if (!IstaSesija(trenutniKorisnik))
                    return;

                if (postojeci != null)
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Korisnik s tim emailom već postoji.");

                    return;
                }

                // SIGURNO HASHIRANJE LOZINKE

                var rezultat = await Task.Run(
                    () => _passwordService
                        .HashirajLozinku(lozinka));

                if (!IstaSesija(trenutniKorisnik))
                    return;

                // KREIRANJE KORISNIKA

                var novi = new Korisnik
                {
                    ImePrezime = ime,
                    Email = email,
                    Telefon = telefon,

                    Lozinka = string.Empty,
                    LozinkaHash = rezultat.Hash,
                    LozinkaSalt = rezultat.Salt,

                    BrojNeuspjesnihPrijava = 0,
                    ZakljucanDo = null,

                    Uloga = uloga,

                    StatusLijecenja = uloga == "Pacijent"
                        ? "Ceka"
                        : string.Empty,

                    Dijagnoza = string.Empty
                };

                await _db.DodajKorisnikaAsync(novi);

                korisnikDodan = true;

                OcistiFormu();

                if (!IstaSesija(trenutniKorisnik))
                    return;

                string prikazUloge =
                    uloga == "Zubotehnicar"
                        ? "Zubotehničar"
                        : uloga;

                await PrikaziPoruku(
                    "Uspješno dodano",
                    $"Korisnik {ime} je uspješno dodan.\n\n" +
                    $"Korisnička uloga: {prikazUloge}");

                if (IstaSesija(trenutniKorisnik))
                {
                    await Shell.Current.GoToAsync("..");
                }
            }
            catch (Exception)
            {
                if (!IstaSesija(trenutniKorisnik))
                    return;

                if (korisnikDodan)
                {
                    await PrikaziPoruku(
                        "Informacija",
                        "Korisnik je sačuvan, ali povratak " +
                        "na prethodnu stranicu nije uspio.");
                }
                else
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Došlo je do greške prilikom " +
                        "dodavanja korisnika.");
                }
            }
            finally
            {
                CuvanjeUToku = false;
            }
        }

        // ==========================================
        // CISCENJE FORME
        // ==========================================

        public void OcistiFormu()
        {
            ImePrezime = string.Empty;
            Email = string.Empty;
            Telefon = string.Empty;
            Lozinka = string.Empty;

            OdabranaUloga = "Pacijent";
        }

        // ==========================================
        // POMOCNE METODE
        // ==========================================

        private bool IstaSesija(Korisnik korisnik)
        {
            return _auth.TrenutniKorisnik == korisnik &&
                   JeAdmin;
        }

        private async Task PrikaziPoruku(
            string naslov,
            string poruka)
        {
            await Application.Current!.MainPage!
                .DisplayAlert(
                    naslov,
                    poruka,
                    "OK");
        }

        public event PropertyChangedEventHandler?
            PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }
    }
}