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

        public DodajKorisnikaViewModel(DatabaseService db)
        {
            _db = db;
            SacuvajCommand = new Command(async () => await Sacuvaj());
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

        public string[] Uloge { get; } = { "Stomatolog", "Zubotehnicar", "Pacijent" };

        private string _odabranaUloga = "Pacijent";
        public string OdabranaUloga
        {
            get => _odabranaUloga;
            set { _odabranaUloga = value; OnPropertyChanged(); }
        }

        public ICommand SacuvajCommand { get; }

        private async Task Sacuvaj()
        {
            if (string.IsNullOrWhiteSpace(ImePrezime) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Lozinka))
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Popunite ime, email i lozinku.", "OK");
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
                Uloga = OdabranaUloga,
                // Status i dijagnozu postavljamo na zadanu vrijednost samo ako je pacijent
                StatusLijecenja = OdabranaUloga == "Pacijent" ? "Ceka" : "",
                Dijagnoza = ""
            };

            await _db.DodajKorisnikaAsync(novi);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", $"Korisnik ({OdabranaUloga}) je dodan.", "OK");
            await Shell.Current.GoToAsync(".."); // Vrati se na listu
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}