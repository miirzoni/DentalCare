using DentalCare.Mobile.Services;

namespace DentalCare.Mobile
{
    public partial class App : Application
    {
        private readonly DatabaseService _db;

        public App(DatabaseService db)
        {
            InitializeComponent();

            _db = db;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            var indikator = new ActivityIndicator
            {
                IsRunning = true,
                Color = Colors.DodgerBlue,
                WidthRequest = 45,
                HeightRequest = 45
            };

            var poruka = new Label
            {
                Text = "Pokretanje DentalCare aplikacije...",
                FontSize = 16,
                HorizontalTextAlignment = TextAlignment.Center
            };

            var loadingPage = new ContentPage
            {
                Content = new VerticalStackLayout
                {
                    Padding = 30,
                    Spacing = 20,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,

                    Children =
                    {
                        indikator,
                        poruka
                    }
                }
            };

            var window = new Window(loadingPage);

            bool inicijalizacijaPokrenuta = false;

            loadingPage.Loaded += async (sender, args) =>
            {
                if (inicijalizacijaPokrenuta)
                    return;

                inicijalizacijaPokrenuta = true;

                try
                {
                    // Cekamo da lokalna SQLite baza bude spremna

                    await _db.InitAsync();

                    // Tek nakon uspjesne inicijalizacije
                    // otvaramo glavni dio aplikacije

                    window.Page = new AppShell();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Greska inicijalizacije baze: {ex}");

                    indikator.IsRunning = false;

                    poruka.Text =
                        "Aplikaciju nije moguće pokrenuti.";

                    await loadingPage.DisplayAlert(
                        "Greška",
                        "Došlo je do greške prilikom pokretanja " +
                        "lokalne baze podataka. " +
                        "Ponovo pokrenite aplikaciju.",
                        "OK");
                }
            };

            return window;
        }
    }
}