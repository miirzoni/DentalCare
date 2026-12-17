
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly PasswordService _passwordService;

        private bool _registracijaUToku;

        public RegisterViewModel(
            DatabaseService db,
            PasswordService passwordService)
        {
            _db = db;
            _passwordService = passwordService;

            RegistrujCommand = new Command(async () => await Registruj());
            IdiNaLoginCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//LoginPage"));
        }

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

        private string _lozinka = string.Empty;
        public string Lozinka
        {
            get => _lozinka;
            set
            {
                _lozinka = value;
                OnPropertyChanged();
            }
        }

        private string _potvrdaLozinke = string.Empty;
        public string PotvrdaLozinke
        {
            get => _potvrdaLozinke;
            set
            {
                _potvrdaLozinke = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegistrujCommand { get; }
        public ICommand IdiNaLoginCommand { get; }

        // ==========================================
        // REGISTRACIJA
        // ==========================================

        private async Task Registruj()
        {
            if (_registracijaUToku)
                return;

            _registracijaUToku = true;

            try
            {
                string ime = ImePrezime.Trim();
                string email = Email.Trim();
                string telefon = Telefon.Trim();

                if (string.IsNullOrWhiteSpace(ime) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(Lozinka))
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Popunite sva obavezna polja.",
                        "OK");

                    return;
                }

                if (Lozinka.Length < 8)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Lozinka mora sadržavati najmanje 8 znakova.",
                        "OK");

                    return;
                }

                if (Lozinka != PotvrdaLozinke)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Lozinke se ne poklapaju.",
                        "OK");

                    return;
                }

                // Provjera postojećeg emaila
                var postojeci = await _db.KorisnikPoEmailAsync(email);

                if (postojeci != null)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Korisnik s tim emailom već postoji.",
                        "OK");

                    return;
                }

                // Sigurno hashiranje lozinke
                var rezultat = _passwordService.HashirajLozinku(Lozinka);

                var novi = new Korisnik
                {
                    ImePrezime = ime,
                    Email = email,
                    Telefon = telefon,

                    // Obična lozinka se ne sprema.
                    Lozinka = string.Empty,

                    LozinkaHash = rezultat.Hash,
                    LozinkaSalt = rezultat.Salt,

                    BrojNeuspjesnihPrijava = 0,
                    ZakljucanDo = null,

                    Uloga = "Pacijent",
                    StatusLijecenja = "Ceka",
                    Dijagnoza = string.Empty
                };

                await _db.DodajKorisnikaAsync(novi);

                // Čišćenje polja lozinke iz ViewModela
                Lozinka = string.Empty;
                PotvrdaLozinke = string.Empty;

                await Application.Current!.MainPage!.DisplayAlert(
                    "Uspjeh",
                    "Registracija uspješna! Sačekajte odobrenje ordinacije prije prijave.",
                    "OK");

                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom registracije. Pokušajte ponovo.",
                    "OK");
            }
            finally
            {
                _registracijaUToku = false;
            }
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
