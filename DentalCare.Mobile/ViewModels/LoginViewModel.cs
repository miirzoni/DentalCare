using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DentalCare.Mobile.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _auth;

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;
            // Ovdje koristimo async lambdu da bi Command mogao čekati PrijaviAsync
            PrijaviCommand = new Command(async () => await Prijavi());
            IdiNaRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));
        }

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        private string _lozinka = string.Empty;
        public string Lozinka
        {
            get => _lozinka;
            set { _lozinka = value; OnPropertyChanged(); }
        }

        public ICommand PrijaviCommand { get; }
        public ICommand IdiNaRegisterCommand { get; }

        private async Task Prijavi()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Lozinka))
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Unesite korisničko ime i lozinku.", "OK");
                return;
            }

            // Ovdje pozivamo async verziju iz AuthService
            bool uspjesno = await _auth.PrijaviAsync(Username, Lozinka);

            if (!uspjesno)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", "Pogrešno korisničko ime ili lozinka.", "OK");
                return;
            }

            await Shell.Current.GoToAsync(nameof(DashboardPage));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}