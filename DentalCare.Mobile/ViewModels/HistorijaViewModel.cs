using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class HistorijaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private int _verzijaUcitavanja;

        public HistorijaViewModel(
            DatabaseService db,
            AuthService auth)
        {
            _db = db;
            _auth = auth;

            UcitajHistorijuCommand = new Command(
                async () => await UcitajHistoriju());
        }

        // ==========================================
        // KOLEKCIJA
        // ==========================================

        public ObservableCollection<Termin> ZavrseniTermini { get; }
            = new();

        // ==========================================
        // KORISNICKE ULOGE
        // ==========================================

        public bool JePacijent =>
            _auth.TrenutniKorisnik?.Uloga == "Pacijent";

        public bool JeAdmin =>
            _auth.TrenutniKorisnik?.Uloga == "Stomatolog" ||
            _auth.TrenutniKorisnik?.Uloga == "Zubotehnicar";

        // ==========================================
        // ZAGLAVLJE
        // ==========================================

        public string Naslov =>
            JePacijent
                ? "Moja historija posjeta"
                : JeAdmin
                    ? "Historija svih pacijenata"
                    : "Historija posjeta";

        public string Podnaslov =>
            JePacijent
                ? "Pregled vaših prethodnih dentalnih posjeta"
                : "Evidencija prethodnih dentalnih posjeta";

        public string NaslovListe =>
            JePacijent
                ? "Moje prethodne posjete"
                : "Prethodne posjete pacijenata";

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoTretmana =>
            ZavrseniTermini.Count;

        public bool ImaHistorije =>
            ZavrseniTermini.Count > 0;

        public bool NemaHistorije =>
            ZavrseniTermini.Count == 0;

        public string PorukaPrazneHistorije =>
            JePacijent
                ? "Još nemate evidentiranih završenih posjeta."
                : "Trenutno nema evidentiranih završenih posjeta pacijenata.";

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajHistorijuCommand { get; }

        // ==========================================
        // UCITAVANJE HISTORIJE
        // ==========================================

        public async Task UcitajHistoriju()
        {
            int verzija = ++_verzijaUcitavanja;

            ZavrseniTermini.Clear();

            OsvjeziPrikaz();

            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null)
                return;

            bool jePacijent = korisnik.Uloga == "Pacijent";

            bool jeAdmin =
                korisnik.Uloga == "Stomatolog" ||
                korisnik.Uloga == "Zubotehnicar";

            if (!jePacijent && !jeAdmin)
                return;

            try
            {
                List<Termin> filtrirani;

                if (jePacijent)
                {
                    // Pacijent vidi samo svoje zavrsene termine

                    var mojiTermini =
                        await _db.TerminiPacijentaAsync(korisnik.Id);

                    filtrirani = mojiTermini
                        .Where(t =>
                            t.Status == "Zavrsen" &&
                            t.PacijentId == korisnik.Id)
                        .OrderByDescending(t => t.DatumVrijeme)
                        .ToList();

                    foreach (var t in filtrirani)
                    {
                        // Pacijentu nije potrebno prikazivati
                        // njegovo ime na svakoj kartici

                        t.ImePacijenta = string.Empty;
                    }
                }
                else
                {
                    // Stomatolog i zubotehnicar
                    // vide sve zavrsene termine

                    var sviTermini =
                        await _db.SviTerminiAsync();

                    var sviKorisnici =
                        await _db.SviKorisniciAsync();

                    filtrirani = sviTermini
                        .Where(t => t.Status == "Zavrsen")
                        .OrderByDescending(t => t.DatumVrijeme)
                        .ToList();

                    foreach (var t in filtrirani)
                    {
                        t.ImePacijenta = string.Empty;

                        if (t.PacijentId.HasValue)
                        {
                            var pacijent = sviKorisnici
                                .FirstOrDefault(k =>
                                    k.Id == t.PacijentId.Value);

                            t.ImePacijenta =
                                pacijent?.ImePrezime ?? string.Empty;
                        }
                    }
                }

                // Provjera da se korisnik nije promijenio
                // tokom asinhronog ucitavanja

                if (verzija != _verzijaUcitavanja ||
                    _auth.TrenutniKorisnik != korisnik)
                    return;

                foreach (var t in filtrirani)
                {
                    ZavrseniTermini.Add(t);
                }

                OsvjeziPrikaz();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja ||
                    _auth.TrenutniKorisnik != korisnik)
                    return;

                ZavrseniTermini.Clear();

                OsvjeziPrikaz();

                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Došlo je do greške prilikom učitavanja historije.",
                    "OK");
            }
        }

        // ==========================================
        // OSVJEZAVANJE PRIKAZA
        // ==========================================

        private void OsvjeziPrikaz()
        {
            OnPropertyChanged(nameof(JePacijent));
            OnPropertyChanged(nameof(JeAdmin));

            OnPropertyChanged(nameof(Naslov));
            OnPropertyChanged(nameof(Podnaslov));
            OnPropertyChanged(nameof(NaslovListe));

            OnPropertyChanged(nameof(UkupnoTretmana));
            OnPropertyChanged(nameof(ImaHistorije));
            OnPropertyChanged(nameof(NemaHistorije));

            OnPropertyChanged(nameof(PorukaPrazneHistorije));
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