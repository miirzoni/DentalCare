using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views; // DODANO za nameof(PacijentiPage)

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

            // TerminiPage još ne postoji – ostavi poruku
            TerminiCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Termini – u izradi.", "OK"));

            // ISPRAVLJENO: PacijentiPage je sada ruta, ne ShellContent
            PacijentiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(PacijentiPage)));

            TretmaniCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Tretmani – u izradi.", "OK"));

            StatistikaCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Statistika – u izradi.", "OK"));

            MojiTerminiCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Moji termini – u izradi.", "OK"));

            ZakaziTerminCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Zakaži termin – u izradi.", "OK"));

            HistorijaCommand = new Command(async () =>
                await Application.Current.MainPage.DisplayAlert("Info", "Historija – u izradi.", "OK"));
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

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}