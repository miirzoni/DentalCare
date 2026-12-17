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
            Routing.RegisterRoute(nameof(HistorijaPage), typeof(HistorijaPage));
            Routing.RegisterRoute(nameof(ProfilPage), typeof(ProfilPage));
            Routing.RegisterRoute(nameof(TretmaniPage), typeof(TretmaniPage));
            Routing.RegisterRoute(nameof(UslugePage), typeof(UslugePage));
            Routing.RegisterRoute(nameof(StatistikaPage), typeof(StatistikaPage));
        }
    }
}