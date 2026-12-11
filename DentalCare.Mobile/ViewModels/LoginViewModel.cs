using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views;

namespace DentalCare.Mobile.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _auth;

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;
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

            // Sada dobijamo string? (null = uspjeh, poruka = greška)
            string? greska = await _auth.PrijaviAsync(Username, Lozinka);

            if (greska != null)
            {
                await Application.Current.MainPage.DisplayAlert("Greška", greska, "OK");
                return;
            }

            await Shell.Current.GoToAsync(nameof(DashboardPage));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}