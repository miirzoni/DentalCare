using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class ProfilViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;
        private readonly PasswordService _passwordService;

        private bool _obradaUToku;

        public ProfilViewModel(
            DatabaseService db,
            AuthService auth,
            PasswordService passwordService)
        {
            _db = db;
            _auth = auth;
            _passwordService = passwordService;

            SacuvajCommand = new Command(
                async () => await Sacuvaj());

            PromijeniLozinkuCommand = new Command(
                async () => await PromijeniLozinku());
        }

        // ==========================================
        // ZAGLAVLJE PROFILA
        // ==========================================

        public string ImeProfila =>
            _auth.TrenutniKorisnik?.ImePrezime ?? string.Empty;

        public string Uloga
        {
            get
            {
                var uloga = _auth.TrenutniKorisnik?.Uloga;

                return uloga switch
                {
                    "Zubotehnicar" => "Zubotehničar",
                    "Stomatolog" => "Stomatolog",
                    "Pacijent" => "Pacijent",
                    _ => uloga ?? string.Empty
                };
            }
        }

        // ==========================================
        // LICNI PODACI
        // ==========================================

        private string _imePrezime = string.Empty;

        public string ImePrezime
        {
            get => _imePrezime;
            set
            {
                _imePrezime = value;
                OnPropertyChanged();
            }
        }

        private string _email = string.Empty;

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        private string _telefon = string.Empty;

        public string Telefon
        {
            get => _telefon;
            set
            {
                _telefon = value;
                OnPropertyChanged();
            }
        }

        // ==========================================
        // POLJA ZA PROMJENU LOZINKE
        // ==========================================

        private string _trenutnaLozinka = string.Empty;

        public string TrenutnaLozinka
        {
            get => _trenutnaLozinka;
            set
            {
                _trenutnaLozinka = value;
                OnPropertyChanged();
            }
        }

        private string _novaLozinka = string.Empty;

        public string NovaLozinka
        {
            get => _novaLozinka;
            set
            {
                _novaLozinka = value;
                OnPropertyChanged();
            }
        }

        private string _potvrdaNoveLozinke = string.Empty;

        public string PotvrdaNoveLozinke
        {
            get => _potvrdaNoveLozinke;
            set
            {
                _potvrdaNoveLozinke = value;
                OnPropertyChanged();
            }
        }

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand SacuvajCommand { get; }

        public ICommand PromijeniLozinkuCommand { get; }

        // ==========================================
        // UCITAVANJE PODATAKA
        // ==========================================

        public void UcitajPodatke()
        {
            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null)
            {
                ImePrezime = string.Empty;
                Email = string.Empty;
                Telefon = string.Empty;

                OcistiPoljaLozinke();

                OnPropertyChanged(nameof(ImeProfila));
                OnPropertyChanged(nameof(Uloga));

                return;
            }

            ImePrezime = korisnik.ImePrezime;
            Email = korisnik.Email;
            Telefon = korisnik.Telefon;

            OcistiPoljaLozinke();

            OnPropertyChanged(nameof(ImeProfila));
            OnPropertyChanged(nameof(Uloga));
        }

        // ==========================================
        // AZURIRANJE PROFILA
        // ==========================================

        private async Task Sacuvaj()
        {
            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null || _obradaUToku)
                return;

            _obradaUToku = true;

            try
            {
                string ime = (ImePrezime ?? string.Empty).Trim();
                string email = (Email ?? string.Empty).Trim();
                string telefon = (Telefon ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(ime) ||
                    string.IsNullOrWhiteSpace(email))
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Ime i email su obavezni.",
                        "OK");

                    return;
                }

                var postojeci =
                    await _db.KorisnikPoEmailAsync(email);

                if (postojeci != null &&
                    postojeci.Id != korisnik.Id)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Korisnik s tim emailom već postoji.",
                        "OK");

                    return;
                }

                var zapis =
                    await _db.KorisnikPoIdAsync(korisnik.Id);

                if (zapis == null ||
                    _auth.TrenutniKorisnik != korisnik)
                    return;

                zapis.ImePrezime = ime;
                zapis.Email = email;
                zapis.Telefon = telefon;

                int rezultat =
                    await _db.AzurirajKorisnikaAsync(zapis);

                if (rezultat == 0)
                    throw new InvalidOperationException();

                korisnik.ImePrezime = ime;
                korisnik.Email = email;
                korisnik.Telefon = telefon;

                ImePrezime = ime;
                Email = email;
                Telefon = telefon;

                // Osvjezavanje imena u zaglavlju

                OnPropertyChanged(nameof(ImeProfila));

                await Application.Current!.MainPage!.DisplayAlert(
                    "Uspjeh",
                    "Podaci su ažurirani.",
                    "OK");
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom ažuriranja podataka.",
                    "OK");
            }
            finally
            {
                _obradaUToku = false;
            }
        }

        // ==========================================
        // SIGURNA PROMJENA LOZINKE
        // ==========================================

        private async Task PromijeniLozinku()
        {
            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null || _obradaUToku)
                return;

            _obradaUToku = true;

            try
            {
                string trenutna = TrenutnaLozinka;
                string nova = NovaLozinka;
                string potvrda = PotvrdaNoveLozinke;

                if (string.IsNullOrWhiteSpace(trenutna) ||
                    string.IsNullOrWhiteSpace(nova) ||
                    string.IsNullOrWhiteSpace(potvrda))
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Popunite sva polja za promjenu lozinke.",
                        "OK");

                    return;
                }

                if (nova != potvrda)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Nova lozinka i potvrda se ne poklapaju.",
                        "OK");

                    return;
                }

                if (nova.Length < 8)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Nova lozinka mora imati najmanje 8 znakova.",
                        "OK");

                    return;
                }

                var zapis =
                    await _db.KorisnikPoIdAsync(korisnik.Id);

                if (zapis == null ||
                    _auth.TrenutniKorisnik != korisnik)
                    return;

                // Provjera trenutne lozinke

                bool ispravnaLozinka =
                    _passwordService.ProvjeriLozinku(
                        trenutna,
                        zapis.LozinkaHash,
                        zapis.LozinkaSalt);

                if (!ispravnaLozinka)
                {
                    TrenutnaLozinka = string.Empty;

                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Trenutna lozinka nije ispravna.",
                        "OK");

                    return;
                }

                if (nova == trenutna)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Nova lozinka mora biti drugačija od trenutne.",
                        "OK");

                    return;
                }

                // Generisanje novog hasha i salta

                var rezultat =
                    _passwordService.HashirajLozinku(nova);

                zapis.LozinkaHash = rezultat.Hash;
                zapis.LozinkaSalt = rezultat.Salt;

                // Lozinka se ne cuva kao obican tekst

                zapis.Lozinka = string.Empty;

                zapis.BrojNeuspjesnihPrijava = 0;
                zapis.ZakljucanDo = null;

                int azurirano =
                    await _db.AzurirajKorisnikaAsync(zapis);

                if (azurirano == 0)
                    throw new InvalidOperationException();

                korisnik.LozinkaHash = zapis.LozinkaHash;
                korisnik.LozinkaSalt = zapis.LozinkaSalt;
                korisnik.Lozinka = string.Empty;

                korisnik.BrojNeuspjesnihPrijava = 0;
                korisnik.ZakljucanDo = null;

                OcistiPoljaLozinke();

                await Application.Current!.MainPage!.DisplayAlert(
                    "Uspjeh",
                    "Lozinka je uspješno promijenjena.",
                    "OK");
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom promjene lozinke.",
                    "OK");
            }
            finally
            {
                _obradaUToku = false;
            }
        }

        // ==========================================
        // CISCENJE POLJA
        // ==========================================

        private void OcistiPoljaLozinke()
        {
            TrenutnaLozinka = string.Empty;
            NovaLozinka = string.Empty;
            PotvrdaNoveLozinke = string.Empty;
        }

        // ==========================================
        // PROPERTY CHANGED
        // ==========================================

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }
    }
}