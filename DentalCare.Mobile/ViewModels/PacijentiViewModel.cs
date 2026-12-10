using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views; // DODANO

namespace DentalCare.Mobile.ViewModels
{
    public class PacijentiViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;

        public PacijentiViewModel(DatabaseService db)
        {
            _db = db;
            UcitajPacijenteCommand = new Command(async () => await UcitajPacijente());
            DodajPacijentaCommand = new Command(async () => await DodajPacijenta());
            ObrisiPacijentaCommand = new Command<Korisnik>(async (p) => await ObrisiPacijenta(p));
            UrediPacijentaCommand = new Command<Korisnik>(async (p) => await UrediPacijenta(p));
        }

        public ObservableCollection<Korisnik> Pacijenti { get; } = new();

        public ICommand UcitajPacijenteCommand { get; }
        public ICommand DodajPacijentaCommand { get; }
        public ICommand ObrisiPacijentaCommand { get; }
        public ICommand UrediPacijentaCommand { get; }

        public async Task UcitajPacijente()
        {
            Pacijenti.Clear();
            var lista = await _db.SviPacijentiAsync();
            foreach (var p in lista)
                Pacijenti.Add(p);
        }

        private async Task DodajPacijenta()
        {
            // ISPRAVLJENO: navigiraj na formu za dodavanje
            await Shell.Current.GoToAsync(nameof(DodajKorisnikaPage));
        }

        private async Task ObrisiPacijenta(Korisnik pacijent)
        {
            bool potvrda = await Application.Current.MainPage.DisplayAlert(
                "Brisanje",
                $"Obrisati pacijenta {pacijent.ImePrezime}?",
                "Da", "Ne");

            if (!potvrda) return;

            await _db.ObrisiKorisnikaAsync(pacijent);
            Pacijenti.Remove(pacijent);
        }

        private async Task UrediPacijenta(Korisnik pacijent)
        {
            // ISPRAVLJENO: navigiraj na formu za uređivanje (kasnije)
            await Application.Current.MainPage.DisplayAlert("Info", "Uređivanje pacijenta – u izradi.", "OK");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}