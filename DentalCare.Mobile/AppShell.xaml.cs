using DentalCare.Mobile.Views;

namespace DentalCare.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registracija ruta (za stranice koje nisu ShellContent)
            Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
            Routing.RegisterRoute(nameof(PacijentiPage), typeof(PacijentiPage));
            Routing.RegisterRoute(nameof(DodajKorisnikaPage), typeof(DodajKorisnikaPage)); // DODANO
        }
    }
}