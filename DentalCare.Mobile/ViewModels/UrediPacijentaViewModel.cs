using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    [QueryProperty(nameof(PacijentId), "pacijentId")]
    public class UrediPacijentaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private Korisnik? _pacijent;

        public UrediPacijentaViewModel(DatabaseService db)
        {
            _db = db;
            SacuvajCommand = new Command(async () => await Sacuvaj());
        }

        public int PacijentId { get; set; }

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

        public string[] StatusiLijecenja { get; } = { "Ceka", "U procesu", "Zavrsen" };

        private string _statusLijecenja = "Ceka";
        public string StatusLijecenja
        {
            get => _statusLijecenja;
            set { _statusLijecenja = value; OnPropertyChanged(); }
        }

        private string _dijagnoza = string.Empty;
        public string Dijagnoza
        {
            get => _dijagnoza;
            set { _dijagnoza = value; OnPropertyChanged(); }
        }

        public ICommand SacuvajCommand { get; }

        public async Task UcitajPacijenta(int id)
        {
            _pacijent = await _db.KorisnikPoIdAsync(id);
            if (_pacijent != null)
            {
                ImePrezime = _pacijent.ImePrezime;
                Email = _pacijent.Email;
                Telefon = _pacijent.Telefon;
                StatusLijecenja = _pacijent.StatusLijecenja;
                Dijagnoza = _pacijent.Dijagnoza;
            }
        }

        private async Task Sacuvaj()
        {
            if (_pacijent == null) return;

            _pacijent.ImePrezime = ImePrezime;
            _pacijent.Email = Email;
            _pacijent.Telefon = Telefon;
            _pacijent.StatusLijecenja = StatusLijecenja;
            _pacijent.Dijagnoza = Dijagnoza;

            await _db.AzurirajKorisnikaAsync(_pacijent);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Podaci su ažurirani.", "OK");
            await Shell.Current.GoToAsync(".."); // Vrati se na listu
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}