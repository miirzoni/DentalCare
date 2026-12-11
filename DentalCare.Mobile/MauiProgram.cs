using Microsoft.Extensions.Logging;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.ViewModels;
using DentalCare.Mobile.Views;

namespace DentalCare.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Putanja do baze
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "dentalcare.db3");

            // Registracija servisa
            builder.Services.AddSingleton(new DatabaseService(dbPath));
            builder.Services.AddSingleton<AuthService>();

            // Registracija ViewModela
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<PacijentiViewModel>();
            builder.Services.AddTransient<DodajKorisnikaViewModel>();
            builder.Services.AddTransient<UrediPacijentaViewModel>();
            builder.Services.AddTransient<KreirajTerminViewModel>();
            builder.Services.AddTransient<TerminiViewModel>();
            builder.Services.AddTransient<ZakaziTerminViewModel>();
            builder.Services.AddTransient<MojiTerminiViewModel>(); // DODANO

            // Registracija stranica
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<PacijentiPage>();
            builder.Services.AddTransient<DodajKorisnikaPage>();
            builder.Services.AddTransient<UrediPacijentaPage>();
            builder.Services.AddTransient<KreirajTerminPage>();
            builder.Services.AddTransient<TerminiPage>();
            builder.Services.AddTransient<ZakaziTerminPage>();
            builder.Services.AddTransient<MojiTerminiPage>(); // DODANO

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}