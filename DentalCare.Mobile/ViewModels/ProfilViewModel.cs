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

        public ProfilViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;
            SacuvajCommand = new Command(async () => await Sacuvaj());
            PromijeniLozinkuCommand = new Command(async () => await PromijeniLozinku());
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

        // Polja za promjenu lozinke
        private string _trenutnaLozinka = string.Empty;
        public string TrenutnaLozinka
        {
            get => _trenutnaLozinka;
            set { _trenutnaLozinka = value; OnPropertyChanged(); }
        }

        private string _novaLozinka = string.Empty;
        public string NovaLozinka
        {
            get => _novaLozinka;
            set { _novaLozinka = value; OnPropertyChanged(); }
        }

        private string _potvrdaNoveLozinke = string.Empty;
        public string PotvrdaNoveLozinke
        {
            get => _potvrdaNoveLozinke;
            set { _potvrdaNoveLozinke = value; OnPropertyChanged(); }
        }

        public ICommand SacuvajCommand { get; }
        public ICommand PromijeniLozinkuCommand { get; }

        public void UcitajPodatke()
        {
            if (_auth.TrenutniKorisnik == null) return;
            ImePrezime = _auth.TrenutniKorisnik.ImePrezime;
            Email = _auth.TrenutniKorisnik.Email;
            Telefon = _auth.TrenutniKorisnik.Telefon;
            TrenutnaLozinka = string.Empty;
            NovaLozinka = string.Empty;
            PotvrdaNoveLozinke = string.Empty;
        }

        private async Task Sacuvaj()
        {
            if (_auth.TrenutniKorisnik == null) return;

            if (string.IsNullOrWhiteSpace(ImePrezime) || string.IsNullOrWhiteSpace(Email))
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Ime i email su obavezni.", "OK");
                return;
            }

            _auth.TrenutniKorisnik.ImePrezime = ImePrezime;
            _auth.TrenutniKorisnik.Email = Email;
            _auth.TrenutniKorisnik.Telefon = Telefon;

            await _db.AzurirajKorisnikaAsync(_auth.TrenutniKorisnik);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Podaci su ažurirani.", "OK");
        }

        private async Task PromijeniLozinku()
        {
            if (_auth.TrenutniKorisnik == null) return;

            if (string.IsNullOrWhiteSpace(TrenutnaLozinka) ||
                string.IsNullOrWhiteSpace(NovaLozinka) ||
                string.IsNullOrWhiteSpace(PotvrdaNoveLozinke))
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Popunite sva polja za promjenu lozinke.", "OK");
                return;
            }

            if (_auth.TrenutniKorisnik.Lozinka != TrenutnaLozinka)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Trenutna lozinka nije ispravna.", "OK");
                return;
            }

            if (NovaLozinka != PotvrdaNoveLozinke)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Nova lozinka i potvrda se ne poklapaju.", "OK");
                return;
            }

            if (NovaLozinka.Length < 6)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Nova lozinka mora imati najmanje 6 znakova.", "OK");
                return;
            }

            _auth.TrenutniKorisnik.Lozinka = NovaLozinka;
            await _db.AzurirajKorisnikaAsync(_auth.TrenutniKorisnik);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Lozinka je uspješno promijenjena.", "OK");
            TrenutnaLozinka = string.Empty;
            NovaLozinka = string.Empty;
            PotvrdaNoveLozinke = string.Empty;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}