using DentalCare.Mobile.Views;

namespace DentalCare.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
            Routing.RegisterRoute(nameof(PacijentiPage), typeof(PacijentiPage));
            Routing.RegisterRoute(nameof(DodajKorisnikaPage), typeof(DodajKorisnikaPage));
            Routing.RegisterRoute(nameof(UrediPacijentaPage), typeof(UrediPacijentaPage));
            Routing.RegisterRoute(nameof(KreirajTerminPage), typeof(KreirajTerminPage));
            Routing.RegisterRoute(nameof(TerminiPage), typeof(TerminiPage));
            Routing.RegisterRoute(nameof(ZakaziTerminPage), typeof(ZakaziTerminPage)); // DODANO
            Routing.RegisterRoute(nameof(MojiTerminiPage), typeof(MojiTerminiPage));
        }
    }
}