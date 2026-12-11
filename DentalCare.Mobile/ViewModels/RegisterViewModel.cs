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

        public RegisterViewModel(DatabaseService db)
        {
            _db = db;
            RegistrujCommand = new Command(async () => await Registruj());
            IdiNaLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        }

        private string _imePrezime = string.Empty;
        public string ImePrezime
        {
            get => _imePrezime;
            set { _imePrezime = value; OnPropertyChanged(); }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _telefon = string.Empty;
        public string Telefon
        {
            get => _telefon;
            set { _telefon = value; OnPropertyChanged(); }
        }

        private string _lozinka = string.Empty;
        public string Lozinka
        {
            get => _lozinka;
            set { _lozinka = value; OnPropertyChanged(); }
        }

        private string _potvrdaLozinke = string.Empty;
        public string PotvrdaLozinke
        {
            get => _potvrdaLozinke;
            set { _potvrdaLozinke = value; OnPropertyChanged(); }
        }

        public ICommand RegistrujCommand { get; }
        public ICommand IdiNaLoginCommand { get; }

        private async Task Registruj()
        {
            if (string.IsNullOrWhiteSpace(ImePrezime) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Lozinka))
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Popunite sva obavezna polja.", "OK");
                return;
            }

            if (Lozinka != PotvrdaLozinke)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Lozinke se ne poklapaju.", "OK");
                return;
            }

            var postojeci = await _db.KorisnikPoEmailAsync(Email);
            if (postojeci != null)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Korisnik s tim emailom već postoji.", "OK");
                return;
            }

            var novi = new Korisnik
            {
                ImePrezime = ImePrezime,
                Email = Email,
                Telefon = Telefon,
                Lozinka = Lozinka,
                Uloga = "Pacijent",
                StatusLijecenja = "Ceka", // Čeka odobrenje doktora
                Dijagnoza = ""
            };

            await _db.DodajKorisnikaAsync(novi);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Registracija uspješna! Sačekajte odobrenje ordinacije prije prijave.", "OK");
            await Shell.Current.GoToAsync("//LoginPage");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}