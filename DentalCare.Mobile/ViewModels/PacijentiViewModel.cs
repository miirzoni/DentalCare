using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views;

namespace DentalCare.Mobile.ViewModels
{
    public class PacijentiViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private List<Korisnik> _sviPacijenti = new();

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

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                Filtriraj();
            }
        }

        public async Task UcitajPacijente()
        {
            _sviPacijenti.Clear();
            var lista = await _db.SviPacijentiAsync();
            _sviPacijenti.AddRange(lista);
            Filtriraj();
        }

        private void Filtriraj()
        {
            Pacijenti.Clear();
            var filtrirani = string.IsNullOrWhiteSpace(SearchText)
                ? _sviPacijenti
                : _sviPacijenti.Where(p =>
                    p.ImePrezime.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                  .ToList();

            foreach (var p in filtrirani)
                Pacijenti.Add(p);
        }

        private async Task DodajPacijenta()
        {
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
            _sviPacijenti.Remove(pacijent);
            Filtriraj();
        }

        private async Task UrediPacijenta(Korisnik pacijent)
        {
            await Shell.Current.GoToAsync($"{nameof(UrediPacijentaPage)}?pacijentId={pacijent.Id}");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}