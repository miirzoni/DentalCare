using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views;

namespace DentalCare.Mobile.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _auth;

        public DashboardViewModel(AuthService auth)
        {
            _auth = auth;

            OdjaviCommand = new Command(async () =>
            {
                _auth.Odjavi();
                await Shell.Current.GoToAsync("//LoginPage");
            });

            ProfilCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Profil – u izradi.", "OK"));

            // Termini (za admina)
            TerminiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(TerminiPage)));

            PacijentiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(PacijentiPage)));

            TretmaniCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Tretmani – u izradi.", "OK"));

            StatistikaCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Statistika – u izradi.", "OK"));

            // Moji termini 
            MojiTerminiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(MojiTerminiPage)));

            // Zakaži termin (za pacijenta) - ISPRAVLJENO
            ZakaziTerminCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(ZakaziTerminPage)));

            HistorijaCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Historija – u izradi.", "OK"));

            // Kreiraj termine (za admina)
            KreirajTerminCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(KreirajTerminPage)));

            UslugeCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Usluge – u izradi.", "OK"));
        }

        public string ImeKorisnika => _auth.TrenutniKorisnik?.ImePrezime ?? "Korisnik";
        public string Uloga => _auth.TrenutniKorisnik?.Uloga ?? "Nepoznato";

        public bool JeAdmin => Uloga == "Stomatolog" || Uloga == "Zubotehnicar";
        public bool JePacijent => Uloga == "Pacijent";

        public ICommand OdjaviCommand { get; }
        public ICommand ProfilCommand { get; }
        public ICommand TerminiCommand { get; }
        public ICommand PacijentiCommand { get; }
        public ICommand TretmaniCommand { get; }
        public ICommand StatistikaCommand { get; }
        public ICommand MojiTerminiCommand { get; }
        public ICommand ZakaziTerminCommand { get; }
        public ICommand HistorijaCommand { get; }
        public ICommand KreirajTerminCommand { get; }
        public ICommand UslugeCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}