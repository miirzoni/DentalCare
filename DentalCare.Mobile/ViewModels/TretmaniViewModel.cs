using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class TretmaniViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private int _verzijaUcitavanja;

        public TretmaniViewModel(DatabaseService db)
        {
            _db = db;

            UcitajPacijenteCommand = new Command(
                async () => await UcitajPacijente());

            PrikaziKartonCommand = new Command<KartonPacijenta>(
                PrikaziKarton);

            ZatvoriKartonCommand = new Command(ZatvoriKarton);
        }

        // ==========================================
        // KOLEKCIJE
        // ==========================================

        public ObservableCollection<KartonPacijenta> Pacijenti { get; }
            = new();

        public ObservableCollection<Termin> TretmaniPacijenta { get; }
            = new();

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoPacijenata =>
            Pacijenti.Count;

        public int UkupnoTretmana =>
            Pacijenti.Sum(p => p.BrojTretmana);

        public bool NemaPacijenata =>
            Pacijenti.Count == 0;

        public bool ImaPacijenata =>
            Pacijenti.Count > 0;

        // ==========================================
        // ODABRANI PACIJENT
        // ==========================================

        private KartonPacijenta? _odabraniPacijent;

        public KartonPacijenta? OdabraniPacijent
        {
            get => _odabraniPacijent;
            private set
            {
                _odabraniPacijent = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(PrikaziListu));
                OnPropertyChanged(nameof(PrikaziDetalje));
                OnPropertyChanged(nameof(Naslov));
                OnPropertyChanged(nameof(Podnaslov));
            }
        }

        public bool PrikaziListu =>
            OdabraniPacijent == null;

        public bool PrikaziDetalje =>
            OdabraniPacijent != null;

        public string Naslov =>
            PrikaziDetalje
                ? "Karton pacijenta"
                : "Tretmani";

        public string Podnaslov =>
            PrikaziDetalje
                ? OdabraniPacijent?.ImePrezime ?? ""
                : "Pregled kartona i završenih tretmana pacijenata";

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajPacijenteCommand { get; }

        public ICommand PrikaziKartonCommand { get; }

        public ICommand ZatvoriKartonCommand { get; }

        // ==========================================
        // UCITAVANJE PACIJENATA
        // ==========================================

        public async Task UcitajPacijente()
        {
            int verzija = ++_verzijaUcitavanja;

            ZatvoriKarton();

            Pacijenti.Clear();

            OsvjeziStatistiku();

            try
            {
                var sviKorisnici =
                    await _db.SviKorisniciAsync();

                var sviTermini =
                    await _db.SviTerminiAsync();

                if (verzija != _verzijaUcitavanja)
                    return;

                var zavrseniTermini = sviTermini
                    .Where(t =>
                        t.Status == "Zavrsen" &&
                        t.PacijentId.HasValue)
                    .ToLookup(t => t.PacijentId.Value);

                var pacijenti = sviKorisnici
                    .Where(k => k.Uloga == "Pacijent")
                    .OrderBy(k => k.ImePrezime)
                    .ToList();

                foreach (var pacijent in pacijenti)
                {
                    var tretmani = zavrseniTermini[pacijent.Id]
                        .OrderByDescending(t => t.DatumVrijeme)
                        .ToList();

                    if (tretmani.Count == 0)
                        continue;

                    Pacijenti.Add(new KartonPacijenta
                    {
                        Pacijent = pacijent,
                        Tretmani = tretmani
                    });
                }

                OsvjeziStatistiku();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja)
                    return;

                Pacijenti.Clear();

                OsvjeziStatistiku();

                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom učitavanja kartona pacijenata.",
                    "OK");
            }
        }

        // ==========================================
        // OTVARANJE KARTONA
        // ==========================================

        private void PrikaziKarton(KartonPacijenta? pacijent)
        {
            if (pacijent == null)
                return;

            if (!Pacijenti.Contains(pacijent))
                return;

            TretmaniPacijenta.Clear();

            foreach (var tretman in pacijent.Tretmani)
            {
                TretmaniPacijenta.Add(tretman);
            }

            OdabraniPacijent = pacijent;
        }

        // ==========================================
        // ZATVARANJE KARTONA
        // ==========================================

        public void ZatvoriKarton()
        {
            OdabraniPacijent = null;

            TretmaniPacijenta.Clear();
        }

        // ==========================================
        // OSVJEZAVANJE STATISTIKE
        // ==========================================

        private void OsvjeziStatistiku()
        {
            OnPropertyChanged(nameof(UkupnoPacijenata));
            OnPropertyChanged(nameof(UkupnoTretmana));
            OnPropertyChanged(nameof(NemaPacijenata));
            OnPropertyChanged(nameof(ImaPacijenata));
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
    // POMOCNA KLASA ZA KARTON PACIJENTA
    // ==========================================

    public class KartonPacijenta
    {
        public Korisnik Pacijent { get; set; } = null!;

        public List<Termin> Tretmani { get; set; } = new();

        public string ImePrezime =>
            Pacijent.ImePrezime;

        public string Email =>
            Pacijent.Email;

        public int BrojTretmana =>
            Tretmani.Count;

        public string PosljednjiTretman =>
            Tretmani.Count > 0
                ? Tretmani.Max(t => t.DatumVrijeme)
                    .ToString("dd.MM.yyyy.")
                : "Nema tretmana";
    }
}