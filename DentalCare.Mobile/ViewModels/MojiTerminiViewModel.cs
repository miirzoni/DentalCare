using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class MojiTerminiViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        public MojiTerminiViewModel(
            DatabaseService db,
            AuthService auth)
        {
            _db = db;
            _auth = auth;

            UcitajMojeTermineCommand = new Command(
                async () => await UcitajMojeTermine());

            OtkaziTerminCommand = new Command<Termin>(
                async (t) => await OtkaziTermin(t));
        }

        // ==========================================
        // KOLEKCIJE TERMINA
        // ==========================================

        public ObservableCollection<Termin> MojiTermini { get; }
            = new();

        public ObservableCollection<Termin> ZakazaniTermini { get; }
            = new();

        public ObservableCollection<Termin> ZavrseniTermini { get; }
            = new();

        public ObservableCollection<Termin> OstaliTermini { get; }
            = new();

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoTermina =>
            MojiTermini.Count;

        public int BrojZakazanihTermina =>
            ZakazaniTermini.Count;

        public bool ImaZakazanihTermina =>
            ZakazaniTermini.Count > 0;

        public bool NemaZakazanihTermina =>
            ZakazaniTermini.Count == 0;

        public bool ImaZavrsenihTermina =>
            ZavrseniTermini.Count > 0;

        public bool ImaOstalihTermina =>
            OstaliTermini.Count > 0;

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajMojeTermineCommand { get; }

        public ICommand OtkaziTerminCommand { get; }

        // ==========================================
        // UCITAVANJE TERMINA
        // ==========================================

        public async Task UcitajMojeTermine()
        {
            MojiTermini.Clear();
            ZakazaniTermini.Clear();
            ZavrseniTermini.Clear();
            OstaliTermini.Clear();

            if (_auth.TrenutniKorisnik == null)
            {
                OsvjeziStatistiku();
                return;
            }

            var lista = await _db.TerminiPacijentaAsync(
                _auth.TrenutniKorisnik.Id);

            foreach (var t in lista.OrderBy(t => t.DatumVrijeme))
            {
                MojiTermini.Add(t);

                if (t.Status == "Zauzet")
                {
                    ZakazaniTermini.Add(t);
                }
            }

            foreach (var t in lista
                .Where(t => t.Status == "Zavrsen")
                .OrderByDescending(t => t.DatumVrijeme))
            {
                ZavrseniTermini.Add(t);
            }

            foreach (var t in lista
                .Where(t => t.Status != "Zauzet" &&
                            t.Status != "Zavrsen")
                .OrderByDescending(t => t.DatumVrijeme))
            {
                OstaliTermini.Add(t);
            }

            OsvjeziStatistiku();
        }

        // ==========================================
        // OSVJEZAVANJE STATISTIKE
        // ==========================================

        private void OsvjeziStatistiku()
        {
            OnPropertyChanged(nameof(UkupnoTermina));
            OnPropertyChanged(nameof(BrojZakazanihTermina));
            OnPropertyChanged(nameof(ImaZakazanihTermina));
            OnPropertyChanged(nameof(NemaZakazanihTermina));
            OnPropertyChanged(nameof(ImaZavrsenihTermina));
            OnPropertyChanged(nameof(ImaOstalihTermina));
        }

        // ==========================================
        // OTKAZIVANJE TERMINA
        // ==========================================

        private async Task OtkaziTermin(Termin termin)
        {
            if (termin == null)
                return;

            if (termin.Status == "Zavrsen")
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Info",
                    "Ne možete otkazati završen termin.",
                    "OK");

                return;
            }

            if (_auth.TrenutniKorisnik == null ||
                termin.PacijentId != _auth.TrenutniKorisnik.Id ||
                termin.Status != "Zauzet")
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Info",
                    "Ovaj termin nije moguće otkazati.",
                    "OK");

                return;
            }

            bool potvrda =
                await Application.Current!.MainPage!.DisplayAlert(
                    "Otkazivanje",
                    $"Otkazati termin {termin.DatumVrijeme:dd.MM.yyyy HH:mm}?",
                    "Da",
                    "Ne");

            if (!potvrda)
                return;

            if (_auth.TrenutniKorisnik == null ||
                termin.PacijentId != _auth.TrenutniKorisnik.Id ||
                termin.Status != "Zauzet")
                return;

            termin.PacijentId = null;
            termin.Status = "Slobodan";

            await _db.AzurirajTerminAsync(termin);

            await Application.Current!.MainPage!.DisplayAlert(
                "Uspjeh",
                "Termin je otkazan.",
                "OK");

            await UcitajMojeTermine();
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