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

        private bool _akcijaUToku;
        private int _verzijaUcitavanja;

        public PacijentiViewModel(DatabaseService db)
        {
            _db = db;

            UcitajPacijenteCommand = new Command(
                async () => await UcitajPacijente());

            DodajPacijentaCommand = new Command(
                async () => await DodajPacijenta());

            ObrisiPacijentaCommand = new Command<Korisnik>(
                async p => await ObrisiPacijenta(p));

            UrediPacijentaCommand = new Command<Korisnik>(
                async p => await UrediPacijenta(p));

            OcistiPretraguCommand = new Command(() =>
            {
                SearchText = string.Empty;
            });
        }

        // ==========================================
        // KOLEKCIJA
        // ==========================================

        public ObservableCollection<Korisnik> Pacijenti { get; }
            = new();

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoPacijenata =>
            _sviPacijenti.Count;

        public int BrojRezultata =>
            Pacijenti.Count;

        public bool ImaPacijenata =>
            Pacijenti.Count > 0;

        public bool NemaPacijenata =>
            Pacijenti.Count == 0;

        public bool ImaPretrage =>
            !string.IsNullOrWhiteSpace(SearchText);

        public string NaslovPraznogStanja =>
            ImaPretrage
                ? "Nema rezultata pretrage"
                : "Nema registrovanih pacijenata";

        public string PorukaPraznogStanja =>
            ImaPretrage
                ? "Pokušajte pretražiti drugo ime ili email."
                : "Dodajte novog pacijenta kako biste započeli evidenciju.";

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajPacijenteCommand { get; }

        public ICommand DodajPacijentaCommand { get; }

        public ICommand ObrisiPacijentaCommand { get; }

        public ICommand UrediPacijentaCommand { get; }

        public ICommand OcistiPretraguCommand { get; }

        // ==========================================
        // PRETRAGA
        // ==========================================

        private string _searchText = string.Empty;

        public string SearchText
        {
            get => _searchText;
            set
            {
                var noviTekst = value ?? string.Empty;

                if (_searchText == noviTekst)
                    return;

                _searchText = noviTekst;

                OnPropertyChanged();

                Filtriraj();
            }
        }

        // ==========================================
        // UCITAVANJE PACIJENATA
        // ==========================================

        public async Task UcitajPacijente()
        {
            int verzija = ++_verzijaUcitavanja;

            try
            {
                var lista = await _db.SviPacijentiAsync();

                if (verzija != _verzijaUcitavanja)
                    return;

                _sviPacijenti = lista
                    .OrderBy(p => p.ImePrezime)
                    .ToList();

                Filtriraj();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja)
                    return;

                _sviPacijenti.Clear();

                Filtriraj();

                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom učitavanja pacijenata.",
                    "OK");
            }
        }

        // ==========================================
        // FILTRIRANJE
        // ==========================================

        private void Filtriraj()
        {
            string pretraga = SearchText.Trim();

            var filtrirani =
                string.IsNullOrWhiteSpace(pretraga)
                    ? _sviPacijenti
                    : _sviPacijenti
                        .Where(p =>
                            (p.ImePrezime ?? string.Empty)
                                .Contains(
                                    pretraga,
                                    StringComparison.OrdinalIgnoreCase)
                            ||
                            (p.Email ?? string.Empty)
                                .Contains(
                                    pretraga,
                                    StringComparison.OrdinalIgnoreCase))
                        .ToList();

            Pacijenti.Clear();

            foreach (var pacijent in filtrirani)
            {
                Pacijenti.Add(pacijent);
            }

            OsvjeziPrikaz();
        }

        // ==========================================
        // DODAVANJE PACIJENTA
        // ==========================================

        private async Task DodajPacijenta()
        {
            if (_akcijaUToku)
                return;

            _akcijaUToku = true;

            try
            {
                await Shell.Current.GoToAsync(
                    nameof(DodajKorisnikaPage));
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Nije moguće otvoriti stranicu za dodavanje pacijenta.",
                    "OK");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // UREDJIVANJE PACIJENTA
        // ==========================================

        private async Task UrediPacijenta(Korisnik? pacijent)
        {
            if (_akcijaUToku || pacijent == null)
                return;

            if (!_sviPacijenti.Any(p => p.Id == pacijent.Id))
                return;

            _akcijaUToku = true;

            try
            {
                await Shell.Current.GoToAsync(
                    $"{nameof(UrediPacijentaPage)}?pacijentId={pacijent.Id}");
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Nije moguće otvoriti podatke pacijenta.",
                    "OK");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // BRISANJE PACIJENTA
        // ==========================================

        private async Task ObrisiPacijenta(Korisnik? pacijent)
        {
            if (_akcijaUToku || pacijent == null)
                return;

            if (!_sviPacijenti.Any(p => p.Id == pacijent.Id))
                return;

            _akcijaUToku = true;

            try
            {
                bool potvrda =
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Brisanje pacijenta",
                        $"Da li ste sigurni da želite obrisati pacijenta " +
                        $"{pacijent.ImePrezime}?\n\n" +
                        "Ova radnja se ne može poništiti.",
                        "Obriši",
                        "Odustani");

                if (!potvrda)
                    return;

                var postojeciPacijent = _sviPacijenti
                    .FirstOrDefault(p => p.Id == pacijent.Id);

                if (postojeciPacijent == null)
                    return;

                await _db.ObrisiKorisnikaAsync(postojeciPacijent);

                await UcitajPacijente();

                if (!_sviPacijenti.Any(p => p.Id == pacijent.Id))
                {
                    // Lista je osvjezena nakon brisanja.
                    // Nema dodatnog prozora koji prekida rad.
                }
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom brisanja pacijenta.",
                    "OK");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // OSVJEZAVANJE PRIKAZA
        // ==========================================

        private void OsvjeziPrikaz()
        {
            OnPropertyChanged(nameof(UkupnoPacijenata));
            OnPropertyChanged(nameof(BrojRezultata));

            OnPropertyChanged(nameof(ImaPacijenata));
            OnPropertyChanged(nameof(NemaPacijenata));
            OnPropertyChanged(nameof(ImaPretrage));

            OnPropertyChanged(nameof(NaslovPraznogStanja));
            OnPropertyChanged(nameof(PorukaPraznogStanja));
        }

        // ==========================================
        // PROPERTY CHANGED
        // ==========================================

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