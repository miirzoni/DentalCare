using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class StatistikaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private int _verzijaUcitavanja;

        public StatistikaViewModel(DatabaseService db)
        {
            _db = db;

            Periodi = new List<string>
            {
                "Danas",
                "Zadnjih 7 dana"
            };

            UcitajStatistikuCommand = new Command(
                async () => await UcitajStatistiku());

            OdaberiPeriodCommand = new Command<string>(period =>
            {
                if (period != null && Periodi.Contains(period))
                    OdabraniPeriod = period;
            });
        }

        // ==========================================
        // VREMENSKI PERIOD
        // ==========================================

        public List<string> Periodi { get; }

        private string _odabraniPeriod = "Danas";

        public string OdabraniPeriod
        {
            get => _odabraniPeriod;
            set
            {
                if (_odabraniPeriod == value)
                    return;

                _odabraniPeriod = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(PrikaziDanas));
                OnPropertyChanged(nameof(PrikaziZadnjih7));
            }
        }

        public bool PrikaziDanas =>
            OdabraniPeriod == "Danas";

        public bool PrikaziZadnjih7 =>
            OdabraniPeriod == "Zadnjih 7 dana";

        // ==========================================
        // DANASNJA STATISTIKA
        // ==========================================

        private int _danasnjiTermini;

        public int DanasnjiTermini
        {
            get => _danasnjiTermini;
            set
            {
                _danasnjiTermini = value;
                OnPropertyChanged();
                OsvjeziRaspodjelu();
            }
        }

        private int _danasnjiPacijenti;

        public int DanasnjiPacijenti
        {
            get => _danasnjiPacijenti;
            set
            {
                _danasnjiPacijenti = value;
                OnPropertyChanged();
            }
        }

        private int _danasnjiZavrseni;

        public int DanasnjiZavrseni
        {
            get => _danasnjiZavrseni;
            set
            {
                _danasnjiZavrseni = value;
                OnPropertyChanged();
                OsvjeziRaspodjelu();
            }
        }

        private int _danasnjiSlobodni;

        public int DanasnjiSlobodni
        {
            get => _danasnjiSlobodni;
            set
            {
                _danasnjiSlobodni = value;
                OnPropertyChanged();
                OsvjeziRaspodjelu();
            }
        }

        // ==========================================
        // RASPODJELA TERMINA
        // ==========================================

        public int DanasnjiOstali =>
            Math.Max(0,
                DanasnjiTermini -
                DanasnjiZavrseni -
                DanasnjiSlobodni);

        public double UdioZavrsenih =>
            DanasnjiTermini > 0
                ? (double)DanasnjiZavrseni / DanasnjiTermini
                : 0;

        public double UdioSlobodnih =>
            DanasnjiTermini > 0
                ? (double)DanasnjiSlobodni / DanasnjiTermini
                : 0;

        public double UdioOstalih =>
            DanasnjiTermini > 0
                ? (double)DanasnjiOstali / DanasnjiTermini
                : 0;

        public bool ImaDanasnjihTermina =>
            DanasnjiTermini > 0;

        public bool NemaDanasnjihTermina =>
            DanasnjiTermini == 0;

        private void OsvjeziRaspodjelu()
        {
            OnPropertyChanged(nameof(DanasnjiOstali));
            OnPropertyChanged(nameof(UdioZavrsenih));
            OnPropertyChanged(nameof(UdioSlobodnih));
            OnPropertyChanged(nameof(UdioOstalih));

            OnPropertyChanged(nameof(ImaDanasnjihTermina));
            OnPropertyChanged(nameof(NemaDanasnjihTermina));
        }

        // ==========================================
        // SEDMICNA STATISTIKA
        // ==========================================

        public ObservableCollection<DanStatistika>
            Zadnjih7Dana
        { get; } = new();

        public ObservableCollection<DanStatistika>
            DaniGrafikona
        { get; } = new();

        public int SedmicniTermini =>
            Zadnjih7Dana.Sum(d => d.Termini);

        public int SedmicniZavrseni =>
            Zadnjih7Dana.Sum(d => d.Zavrseni);

        public int SedmicniSlobodni =>
            Zadnjih7Dana.Sum(d => d.Slobodni);

        public bool ImaSedmicnihTermina =>
            SedmicniTermini > 0;

        public bool NemaSedmicnihTermina =>
            SedmicniTermini == 0;

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajStatistikuCommand { get; }

        public ICommand OdaberiPeriodCommand { get; }

        // ==========================================
        // UCITAVANJE STATISTIKE
        // ==========================================

        public async Task UcitajStatistiku()
        {
            int verzija = ++_verzijaUcitavanja;

            try
            {
                var termini = await _db.SviTerminiAsync();

                if (verzija != _verzijaUcitavanja)
                    return;

                var danas = DateTime.Today;

                // DANAS

                var danasnji = termini
                    .Where(t => t.DatumVrijeme.Date == danas)
                    .ToList();

                DanasnjiTermini = danasnji.Count;

                DanasnjiZavrseni = danasnji
                    .Count(t => t.Status == "Zavrsen");

                DanasnjiSlobodni = danasnji
                    .Count(t => t.Status == "Slobodan");

                DanasnjiPacijenti = danasnji
                    .Where(t => t.PacijentId.HasValue)
                    .Select(t => t.PacijentId.Value)
                    .Distinct()
                    .Count();

                // ZADNJIH 7 DANA

                var dani = new List<DanStatistika>();

                for (int i = 6; i >= 0; i--)
                {
                    var datum = danas.AddDays(-i);

                    var dnevni = termini
                        .Where(t =>
                            t.DatumVrijeme.Date == datum)
                        .ToList();

                    dani.Add(new DanStatistika
                    {
                        Datum = datum,

                        Termini = dnevni.Count,

                        Zavrseni = dnevni.Count(t =>
                            t.Status == "Zavrsen"),

                        Slobodni = dnevni.Count(t =>
                            t.Status == "Slobodan"),

                        Pacijenti = dnevni
                            .Where(t => t.PacijentId.HasValue)
                            .Select(t => t.PacijentId.Value)
                            .Distinct()
                            .Count()
                    });
                }

                // Visina stubaca u grafikonu

                int maksimum = Math.Max(
                    1,
                    dani.Max(d => d.Termini));

                foreach (var dan in dani)
                {
                    dan.VisinaStubca =
                        (double)dan.Termini / maksimum * 110;
                }

                // Grafikon: od najstarijeg prema najnovijem

                DaniGrafikona.Clear();

                foreach (var dan in dani)
                    DaniGrafikona.Add(dan);

                // Lista: od najnovijeg prema najstarijem

                Zadnjih7Dana.Clear();

                foreach (var dan in dani
                    .OrderByDescending(d => d.Datum))
                {
                    Zadnjih7Dana.Add(dan);
                }

                OnPropertyChanged(nameof(SedmicniTermini));
                OnPropertyChanged(nameof(SedmicniZavrseni));
                OnPropertyChanged(nameof(SedmicniSlobodni));

                OnPropertyChanged(nameof(ImaSedmicnihTermina));
                OnPropertyChanged(nameof(NemaSedmicnihTermina));
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja)
                    return;

                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom učitavanja statistike.",
                    "OK");
            }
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

    // ==========================================
    // POMOCNA KLASA ZA DNEVNU STATISTIKU
    // ==========================================

    public class DanStatistika
    {
        public DateTime Datum { get; set; }

        public int Termini { get; set; }

        public int Zavrseni { get; set; }

        public int Slobodni { get; set; }

        public int Pacijenti { get; set; }

        public double VisinaStubca { get; set; }

        public string DatumStr =>
            Datum.ToString("dd.MM.yyyy.");

        public string KratkiDatum =>
            Datum.ToString("dd.MM.");
    }
}