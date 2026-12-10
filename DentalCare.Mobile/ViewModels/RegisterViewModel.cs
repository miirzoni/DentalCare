using System.Windows.Input;

namespace DentalCare.Mobile.ViewModels
{
    public class RegisterViewModel
    {
        public ICommand RegistrujCommand { get; }
        public ICommand IdiNaLoginCommand { get; }

        public RegisterViewModel()
        {
            RegistrujCommand = new Command(async () =>
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Info",
                    "Registracija je onemogućena u testnom načinu.\nKoristite: admin/admin ili user/user.",
                    "OK");
            });

            IdiNaLoginCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//LoginPage");
            });
        }
    }
}