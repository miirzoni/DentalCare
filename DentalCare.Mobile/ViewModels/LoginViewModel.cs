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

            PrijaviCommand = new Command(
                async () => await Prijavi(),
                () => !IsBusy);

            IdiNaRegisterCommand = new Command(
                async () =>
                    await Shell.Current.GoToAsync("//RegisterPage"),
                () => !IsBusy);
        }

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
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

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (_isBusy == value)
                    return;

                _isBusy = value;

                OnPropertyChanged();

                (PrijaviCommand as Command)?.ChangeCanExecute();
                (IdiNaRegisterCommand as Command)?.ChangeCanExecute();
            }
        }

        public ICommand PrijaviCommand { get; }
        public ICommand IdiNaRegisterCommand { get; }

        // ==========================================
        // SIGURNA PRIJAVA
        // ==========================================

        private async Task Prijavi()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                string username = Username.Trim();
                string lozinka = Lozinka;

                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(lozinka))
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        "Unesite korisničko ime i lozinku.",
                        "OK");

                    return;
                }

                // AuthService provjerava hash lozinke,
                // broj neuspjesnih pokusaja i status racuna.

                string? greska = await _auth.PrijaviAsync(
                    username,
                    lozinka);

                // Uklanjanje lozinke iz polja

                Lozinka = string.Empty;

                if (greska != null)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Greška",
                        greska,
                        "OK");

                    return;
                }

                // Uspjesna prijava

                Username = string.Empty;

                await Shell.Current.GoToAsync(
                    nameof(DashboardPage));
            }
            catch (Exception)
            {
                _auth.Odjavi();

                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom prijave. Pokušajte ponovo.",
                    "OK");
            }
            finally
            {
                Lozinka = string.Empty;
                IsBusy = false;
            }
        }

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