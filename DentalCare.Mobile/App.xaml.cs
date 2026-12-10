using DentalCare.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DentalCare.Mobile
{
    public partial class App : Application
    {
        public App(DatabaseService db)
        {
            InitializeComponent();

            // Inicijalizacija baze (fire-and-forget)
            Task.Run(async () => await db.InitAsync());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}