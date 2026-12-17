using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class ZakaziTerminViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private List<Termin> _sviSlobodniTermini = new();

        private bool _zakazivanjeUToku;
        private bool _ucitavanjeUToku;
        private bool _terminiUcitani;

        private int _verzijaUcitavanja;

        public ZakaziTerminViewModel(
            DatabaseService db,
            AuthService auth)
        {
            _db = db;
            _auth = auth;

            UcitajSlobodneTermineCommand = new Command(
                async () =>
                {
                    if (!ObradaUToku)
                        await UcitajSlobodneTermine();
                });

            ZakaziCommand = new Command<Termin>(
                async termin => await Zakazi(termin));

            OdaberiFilterCommand = new Command<string>(
                filter =>
                {
                    if (ObradaUToku)
                        return;

                    if (filter == "Svi" ||
                        filter == "Danas" ||
                        filter == "Sutra" ||
                        filter == "Ostali")
                    {
                        OdabraniFilter = filter;
                    }
                });
        }

        // ==========================================
        // KONTROLA PRISTUPA
        // ==========================================

        public bool JePacijent =>
            _auth.TrenutniKorisnik?.Uloga == "Pacijent";

        // ==========================================
        // KOLEKCIJE
        // ==========================================

        public ObservableCollection<Termin> SlobodniTermini
        { get; } = new();

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajSlobodneTermineCommand
        { get; }

        public ICommand ZakaziCommand { get; }

        public ICommand OdaberiFilterCommand { get; }

        // ==========================================
        // FILTERI
        // ==========================================

        private string _odabraniFilter = "Svi";

        public string OdabraniFilter
        {
            get => _odabraniFilter;
            set
            {
                if (_odabraniFilter == value)
                    return;

                _odabraniFilter = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(FilterSvi));
                OnPropertyChanged(nameof(FilterDanas));
                OnPropertyChanged(nameof(FilterSutra));
                OnPropertyChanged(nameof(FilterOstali));

                FiltrirajTermine();
            }
        }

        public bool FilterSvi =>
            OdabraniFilter == "Svi";

        public bool FilterDanas =>
            OdabraniFilter == "Danas";

        public bool FilterSutra =>
            OdabraniFilter == "Sutra";

        public bool FilterOstali =>
            OdabraniFilter == "Ostali";

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoSlobodnihTermina =>
            _sviSlobodniTermini.Count;

        public int BrojRezultata =>
            SlobodniTermini.Count;

        public bool ImaTermina =>
            SlobodniTermini.Count > 0;

        public bool NemaTermina =>
            _terminiUcitani &&
            !UcitavanjeUToku &&
            SlobodniTermini.Count == 0;

        public bool GreskaUcitavanja =>
            JePacijent &&
            !_terminiUcitani &&
            !UcitavanjeUToku;

        // ==========================================
        // PRAZNO STANJE
        // ==========================================

        public string NaslovPraznogStanja =>
            OdabraniFilter switch
            {
                "Danas" => "Nema termina za danas",
                "Sutra" => "Nema termina za sutra",
                "Ostali" => "Nema termina za naredne dane",
                _ => "Nema slobodnih termina"
            };

        public string PorukaPraznogStanja =>
            UkupnoSlobodnihTermina == 0
                ? "Trenutno nema dostupnih termina. " +
                  "Pokušajte ponovo kasnije."
                : "Nema slobodnih termina za odabrani period. " +
                  "Odaberite drugi period ili prikažite sve termine.";

        // ==========================================
        // STANJE OBRADE
        // ==========================================

        public bool UcitavanjeUToku
        {
            get => _ucitavanjeUToku;
            private set
            {
                _ucitavanjeUToku = value;

                OnPropertyChanged();

                OsvjeziKontrole();
                OsvjeziStatistiku();
            }
        }

        public bool ZakazivanjeUToku
        {
            get => _zakazivanjeUToku;
            private set
            {
                _zakazivanjeUToku = value;

                OnPropertyChanged();

                OsvjeziKontrole();
            }
        }

        public bool ObradaUToku =>
            UcitavanjeUToku || ZakazivanjeUToku;

        public bool MozeZakazati =>
            JePacijent &&
            _terminiUcitani &&
            !ObradaUToku;

        public bool MozeOsvjeziti =>
            JePacijent && !ObradaUToku;

        // ==========================================
        // UCITAVANJE SLOBODNIH TERMINA
        // ==========================================

        public async Task UcitajSlobodneTermine()
        {
            int verzija = ++_verzijaUcitavanja;

            var korisnik = _auth.TrenutniKorisnik;

            _terminiUcitani = false;

            UcitavanjeUToku = true;

            _sviSlobodniTermini.Clear();
            SlobodniTermini.Clear();

            OsvjeziStatistiku();

            try
            {
                if (korisnik == null || !JePacijent)
                    return;

                var svi = await _db.SviTerminiAsync();

                if (verzija != _verzijaUcitavanja ||
                    !IstaSesija(korisnik))
                {
                    return;
                }

                var sada = DateTime.Now;

                _sviSlobodniTermini = svi
                    .Where(t =>
                        t.Status == "Slobodan" &&
                        t.PacijentId == null &&
                        t.DatumVrijeme >= sada)
                    .OrderBy(t => t.DatumVrijeme)
                    .ToList();

                _terminiUcitani = true;

                FiltrirajTermine();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja ||
                    !IstaSesija(korisnik))
                {
                    return;
                }

                _terminiUcitani = false;

                _sviSlobodniTermini.Clear();
                SlobodniTermini.Clear();

                OsvjeziStatistiku();

                await Application.Current!.MainPage!
                    .DisplayAlert(
                        "Greška",
                        "Nije moguće učitati slobodne termine.",
                        "OK");
            }
            finally
            {
                if (verzija == _verzijaUcitavanja)
                {
                    UcitavanjeUToku = false;

                    OsvjeziStatistiku();
                    OsvjeziKontrole();
                }
            }
        }

        // ==========================================
        // FILTRIRANJE TERMINA
        // ==========================================

        private void FiltrirajTermine()
        {
            SlobodniTermini.Clear();

            if (!JePacijent)
            {
                _sviSlobodniTermini.Clear();

                OsvjeziStatistiku();

                return;
            }

            var sada = DateTime.Now;
            var danas = sada.Date;
            var sutra = danas.AddDays(1);

            // Ukloni termine čije je vrijeme prošlo.

            _sviSlobodniTermini = _sviSlobodniTermini
                .Where(t => t.DatumVrijeme >= sada)
                .ToList();

            IEnumerable<Termin> lista =
                _sviSlobodniTermini;

            switch (OdabraniFilter)
            {
                case "Danas":

                    lista = lista.Where(t =>
                        t.DatumVrijeme.Date == danas);

                    break;

                case "Sutra":

                    lista = lista.Where(t =>
                        t.DatumVrijeme.Date == sutra);

                    break;

                case "Ostali":

                    lista = lista.Where(t =>
                        t.DatumVrijeme.Date > sutra);

                    break;
            }

            foreach (var termin in lista
                         .OrderBy(t => t.DatumVrijeme))
            {
                SlobodniTermini.Add(termin);
            }

            OsvjeziStatistiku();
        }

        // ==========================================
        // ZAKAZIVANJE TERMINA
        // ==========================================

        private async Task Zakazi(Termin? termin)
        {
            if (termin == null || !MozeZakazati)
                return;

            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null)
                return;

            ZakazivanjeUToku = true;

            try
            {
                // Provjera prije prikazivanja potvrde.

                var svi = await _db.SviTerminiAsync();

                if (!IstaSesija(korisnik))
                    return;

                var trenutniTermin = svi.FirstOrDefault(
                    t => t.Id == termin.Id);

                if (!TerminJeDostupan(trenutniTermin))
                {
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Termin nije dostupan",
                            "Odabrani termin više nije slobodan.",
                            "OK");

                    if (IstaSesija(korisnik))
                        await UcitajSlobodneTermine();

                    return;
                }

                // Potvrda rezervacije.

                bool potvrda =
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Potvrda rezervacije",
                            $"Želite li zakazati termin " +
                            $"{trenutniTermin!.DatumVrijeme:dd.MM.yyyy.} " +
                            $"u {trenutniTermin.DatumVrijeme:HH:mm}?",
                            "Zakaži termin",
                            "Odustani");

                if (!potvrda || !IstaSesija(korisnik))
                    return;

                // Ponovna provjera nakon potvrde.

                svi = await _db.SviTerminiAsync();

                if (!IstaSesija(korisnik))
                    return;

                trenutniTermin = svi.FirstOrDefault(
                    t => t.Id == termin.Id);

                if (!TerminJeDostupan(trenutniTermin))
                {
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Termin nije dostupan",
                            "Termin više nije dostupan za " +
                            "zakazivanje. Odaberite drugi termin.",
                            "OK");

                    if (IstaSesija(korisnik))
                        await UcitajSlobodneTermine();

                    return;
                }

                if (trenutniTermin!.DatumVrijeme !=
                    termin.DatumVrijeme)
                {
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Termin je izmijenjen",
                            "Vrijeme termina je promijenjeno. " +
                            "Molimo odaberite termin ponovo.",
                            "OK");

                    if (IstaSesija(korisnik))
                        await UcitajSlobodneTermine();

                    return;
                }

                // Upis rezervacije u SQLite bazu.

                trenutniTermin.PacijentId = korisnik.Id;
                trenutniTermin.Status = "Zauzet";

                await _db.AzurirajTerminAsync(
                    trenutniTermin);

                if (!IstaSesija(korisnik))
                    return;

                // Ukloni rezervisani termin iz liste.

                _sviSlobodniTermini.RemoveAll(
                    t => t.Id == trenutniTermin.Id);

                FiltrirajTermine();

                await Application.Current!.MainPage!
                    .DisplayAlert(
                        "Uspješno zakazano",
                        $"Vaš termin je zakazan za " +
                        $"{trenutniTermin.DatumVrijeme:dd.MM.yyyy.} " +
                        $"u {trenutniTermin.DatumVrijeme:HH:mm}.\n\n" +
                        "Detalje možete pregledati na " +
                        "stranici Moji termini.",
                        "OK");

                if (IstaSesija(korisnik))
                {
                    try
                    {
                        await Shell.Current.GoToAsync("..");
                    }
                    catch (Exception)
                    {
                        await Application.Current!.MainPage!
                            .DisplayAlert(
                                "Informacija",
                                "Termin je zakazan, ali povratak " +
                                "na prethodnu stranicu nije uspio.",
                                "OK");
                    }
                }
            }
            catch (Exception)
            {
                if (IstaSesija(korisnik))
                {
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Greška",
                            "Došlo je do greške prilikom " +
                            "zakazivanja termina.",
                            "OK");

                    if (IstaSesija(korisnik))
                        await UcitajSlobodneTermine();
                }
            }
            finally
            {
                ZakazivanjeUToku = false;
            }
        }

        // ==========================================
        // POMOCNE METODE
        // ==========================================

        private bool TerminJeDostupan(Termin? termin)
        {
            return termin != null &&
                   termin.Status == "Slobodan" &&
                   termin.PacijentId == null &&
                   termin.DatumVrijeme >= DateTime.Now;
        }

        private bool IstaSesija(Korisnik? korisnik)
        {
            return korisnik != null &&
                   _auth.TrenutniKorisnik == korisnik &&
                   JePacijent;
        }

        private void OsvjeziStatistiku()
        {
            OnPropertyChanged(nameof(UkupnoSlobodnihTermina));
            OnPropertyChanged(nameof(BrojRezultata));
            OnPropertyChanged(nameof(ImaTermina));
            OnPropertyChanged(nameof(NemaTermina));
            OnPropertyChanged(nameof(GreskaUcitavanja));
            OnPropertyChanged(nameof(NaslovPraznogStanja));
            OnPropertyChanged(nameof(PorukaPraznogStanja));
        }

        private void OsvjeziKontrole()
        {
            OnPropertyChanged(nameof(ObradaUToku));
            OnPropertyChanged(nameof(MozeZakazati));
            OnPropertyChanged(nameof(MozeOsvjeziti));
        }

        public event PropertyChangedEventHandler?
            PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }
    }
}