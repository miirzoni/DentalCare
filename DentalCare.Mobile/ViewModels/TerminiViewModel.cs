using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class TerminiViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private List<Termin> _sviTermini = new();

        private bool _akcijaUToku;
        private int _verzijaUcitavanja;

        public TerminiViewModel(
            DatabaseService db,
            AuthService auth)
        {
            _db = db;
            _auth = auth;

            UcitajTermineCommand = new Command(
                async () => await UcitajTermine());

            DodijeliTerminCommand = new Command<Termin>(
                async t => await DodijeliTermin(t));

            ObrisiTerminCommand = new Command<Termin>(
                async t => await ObrisiTermin(t));

            OtkaziTerminCommand = new Command<Termin>(
                async t => await OtkaziTermin(t));

            ZavrsiTerminCommand = new Command<Termin>(
                async t => await ZavrsiTermin(t));

            OdaberiFilterCommand = new Command<string>(filter =>
            {
                if (filter == "Svi" ||
                    filter == "Slobodan" ||
                    filter == "Zauzet" ||
                    filter == "Zavrsen")
                {
                    OdabraniFilter = filter;
                }
            });
        }

        // ==========================================
        // KONTROLA PRISTUPA
        // ==========================================

        public bool JeAdmin =>
            _auth.TrenutniKorisnik?.Uloga == "Stomatolog" ||
            _auth.TrenutniKorisnik?.Uloga == "Zubotehnicar";

        // ==========================================
        // KOLEKCIJE
        // ==========================================

        public ObservableCollection<Termin> Termini { get; }
            = new();

        public ObservableCollection<Korisnik> Pacijenti { get; }
            = new();

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoTermina =>
            _sviTermini.Count;

        public int SlobodniTermini =>
            _sviTermini.Count(t => t.Status == "Slobodan");

        public int ZauzetiTermini =>
            _sviTermini.Count(t => t.Status == "Zauzet");

        public int ZavrseniTermini =>
            _sviTermini.Count(t => t.Status == "Zavrsen");

        public int BrojRezultata =>
            Termini.Count;

        public bool NemaTermina =>
            Termini.Count == 0;

        public bool ImaTermina =>
            Termini.Count > 0;

        public string NaslovPraznogStanja =>
            OdabraniFilter == "Svi"
                ? "Nema evidentiranih termina"
                : "Nema termina za odabrani filter";

        public string PorukaPraznogStanja =>
            OdabraniFilter == "Svi"
                ? "Kreirajte nove termine putem početne stranice."
                : "Odaberite drugi filter za pregled termina.";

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
                OnPropertyChanged(nameof(FilterSlobodni));
                OnPropertyChanged(nameof(FilterZauzeti));
                OnPropertyChanged(nameof(FilterZavrseni));

                FiltrirajTermine();
            }
        }

        public bool FilterSvi =>
            OdabraniFilter == "Svi";

        public bool FilterSlobodni =>
            OdabraniFilter == "Slobodan";

        public bool FilterZauzeti =>
            OdabraniFilter == "Zauzet";

        public bool FilterZavrseni =>
            OdabraniFilter == "Zavrsen";

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand UcitajTermineCommand { get; }

        public ICommand DodijeliTerminCommand { get; }

        public ICommand ObrisiTerminCommand { get; }

        public ICommand OtkaziTerminCommand { get; }

        public ICommand ZavrsiTerminCommand { get; }

        public ICommand OdaberiFilterCommand { get; }

        // ==========================================
        // UCITAVANJE TERMINA
        // ==========================================

        public async Task UcitajTermine()
        {
            int verzija = ++_verzijaUcitavanja;

            var korisnik = _auth.TrenutniKorisnik;

            _sviTermini.Clear();
            Termini.Clear();
            Pacijenti.Clear();

            OsvjeziPrikaz();

            if (korisnik == null || !JeAdmin)
                return;

            try
            {
                var sviTermini =
                    await _db.SviTerminiAsync();

                var sviKorisnici =
                    await _db.SviKorisniciAsync();

                if (verzija != _verzijaUcitavanja ||
                    _auth.TrenutniKorisnik != korisnik ||
                    !JeAdmin)
                {
                    return;
                }

                var pacijenti = sviKorisnici
                    .Where(k => k.Uloga == "Pacijent")
                    .OrderBy(k => k.ImePrezime)
                    .ToList();

                foreach (var pacijent in pacijenti)
                {
                    Pacijenti.Add(pacijent);
                }

                foreach (var termin in sviTermini)
                {
                    termin.ImePacijenta = string.Empty;

                    if (termin.PacijentId.HasValue)
                    {
                        var pacijent = pacijenti.FirstOrDefault(
                            p => p.Id == termin.PacijentId.Value);

                        termin.ImePacijenta =
                            pacijent?.ImePrezime ?? string.Empty;
                    }
                }

                _sviTermini = sviTermini
                    .OrderBy(t => t.DatumVrijeme)
                    .ToList();

                FiltrirajTermine();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja ||
                    _auth.TrenutniKorisnik != korisnik)
                {
                    return;
                }

                _sviTermini.Clear();
                Pacijenti.Clear();

                FiltrirajTermine();

                await PrikaziPoruku(
                    "Greška",
                    "Došlo je do greške prilikom učitavanja termina.");
            }
        }

        // ==========================================
        // FILTRIRANJE
        // ==========================================

        private void FiltrirajTermine()
        {
            Termini.Clear();

            if (!JeAdmin)
            {
                _sviTermini.Clear();
                Pacijenti.Clear();

                OsvjeziPrikaz();
                return;
            }

            var filtrirani = OdabraniFilter == "Svi"
                ? _sviTermini
                : _sviTermini
                    .Where(t => t.Status == OdabraniFilter)
                    .ToList();

            // Zavrseni termini: najnoviji prvi.
            // Ostali prikazi: hronoloski redoslijed.

            var sortirani = OdabraniFilter == "Zavrsen"
                ? filtrirani.OrderByDescending(t => t.DatumVrijeme)
                : filtrirani.OrderBy(t => t.DatumVrijeme);

            foreach (var termin in sortirani)
            {
                Termini.Add(termin);
            }

            OsvjeziPrikaz();
        }

        // ==========================================
        // DODJELJIVANJE TERMINA
        // ==========================================

        private async Task DodijeliTermin(Termin? termin)
        {
            if (_akcijaUToku || termin == null || !JeAdmin)
                return;

            var korisnik = _auth.TrenutniKorisnik;

            _akcijaUToku = true;

            try
            {
                var trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Slobodan")
                {
                    await PrikaziPoruku(
                        "Info",
                        "Ovaj termin više nije slobodan.");

                    await UcitajTermine();
                    return;
                }

                var pacijenti = (await _db.SviPacijentiAsync())
                    .OrderBy(p => p.ImePrezime)
                    .ToList();

                if (pacijenti.Count == 0)
                {
                    await PrikaziPoruku(
                        "Nema pacijenata",
                        "Prvo je potrebno registrovati pacijenta.");

                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                // ID osigurava jedinstven izbor pacijenta,
                // cak i kada vise pacijenata ima isto ime.

                var opcije = pacijenti.ToDictionary(
                    p => $"{p.ImePrezime} ({p.Email}) - ID: {p.Id}",
                    p => p);

                var odabranaOpcija =
                    await Application.Current!.MainPage!
                        .DisplayActionSheet(
                            "Odaberite pacijenta",
                            "Odustani",
                            null,
                            opcije.Keys.ToArray());

                if (string.IsNullOrEmpty(odabranaOpcija) ||
                    !opcije.TryGetValue(
                        odabranaOpcija,
                        out var odabraniPacijent))
                {
                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                // Ponovna provjera nakon odabira pacijenta.

                trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Slobodan")
                {
                    await PrikaziPoruku(
                        "Info",
                        "Termin više nije dostupan.");

                    await UcitajTermine();
                    return;
                }

                var postojeciPacijenti =
                    await _db.SviPacijentiAsync();

                if (!postojeciPacijenti.Any(
                    p => p.Id == odabraniPacijent.Id))
                {
                    await PrikaziPoruku(
                        "Info",
                        "Odabrani pacijent više ne postoji.");

                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                trenutni.PacijentId = odabraniPacijent.Id;
                trenutni.Status = "Zauzet";

                await _db.AzurirajTerminAsync(trenutni);

                if (!IstaSesija(korisnik))
                    return;

                await UcitajTermine();

                await PrikaziPoruku(
                    "Uspjeh",
                    $"Termin je dodijeljen pacijentu " +
                    $"{odabraniPacijent.ImePrezime}.");
            }
            catch (Exception)
            {
                await PrikaziPoruku(
                    "Greška",
                    "Došlo je do greške prilikom dodjeljivanja termina.");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // BRISANJE TERMINA
        // ==========================================

        private async Task ObrisiTermin(Termin? termin)
        {
            if (_akcijaUToku || termin == null || !JeAdmin)
                return;

            var korisnik = _auth.TrenutniKorisnik;

            _akcijaUToku = true;

            try
            {
                var trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Slobodan")
                {
                    await PrikaziPoruku(
                        "Info",
                        "Samo slobodni termini se mogu obrisati.");

                    await UcitajTermine();
                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                bool potvrda =
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Brisanje termina",
                            $"Da li želite obrisati termin " +
                            $"{trenutni.DatumVrijeme:dd.MM.yyyy. HH:mm}?\n\n" +
                            "Ova radnja se ne može poništiti.",
                            "Obriši",
                            "Odustani");

                if (!potvrda || !IstaSesija(korisnik))
                    return;

                trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Slobodan")
                {
                    await PrikaziPoruku(
                        "Info",
                        "Termin više nije dostupan za brisanje.");

                    await UcitajTermine();
                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                await _db.ObrisiTerminAsync(trenutni);

                if (IstaSesija(korisnik))
                    await UcitajTermine();
            }
            catch (Exception)
            {
                await PrikaziPoruku(
                    "Greška",
                    "Došlo je do greške prilikom brisanja termina.");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // OTKAZIVANJE TERMINA
        // ==========================================

        private async Task OtkaziTermin(Termin? termin)
        {
            if (_akcijaUToku || termin == null || !JeAdmin)
                return;

            var korisnik = _auth.TrenutniKorisnik;

            _akcijaUToku = true;

            try
            {
                var trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Zauzet")
                {
                    await PrikaziPoruku(
                        "Info",
                        "Samo zauzeti termini se mogu otkazati.");

                    await UcitajTermine();
                    return;
                }

                var pacijentId = trenutni.PacijentId;

                if (!IstaSesija(korisnik))
                    return;

                bool potvrda =
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Otkazivanje termina",
                            $"Da li želite otkazati termin " +
                            $"{trenutni.DatumVrijeme:dd.MM.yyyy. HH:mm}?\n\n" +
                            "Termin će ponovo biti slobodan.",
                            "Otkaži termin",
                            "Odustani");

                if (!potvrda || !IstaSesija(korisnik))
                    return;

                trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Zauzet" ||
                    trenutni.PacijentId != pacijentId)
                {
                    await PrikaziPoruku(
                        "Info",
                        "Podaci termina su u međuvremenu promijenjeni.");

                    await UcitajTermine();
                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                trenutni.PacijentId = null;
                trenutni.Status = "Slobodan";

                await _db.AzurirajTerminAsync(trenutni);

                if (!IstaSesija(korisnik))
                    return;

                await UcitajTermine();

                await PrikaziPoruku(
                    "Uspjeh",
                    "Termin je otkazan i ponovo je slobodan.");
            }
            catch (Exception)
            {
                await PrikaziPoruku(
                    "Greška",
                    "Došlo je do greške prilikom otkazivanja termina.");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // ZAVRSAVANJE TERMINA
        // ==========================================

        private async Task ZavrsiTermin(Termin? termin)
        {
            if (_akcijaUToku || termin == null || !JeAdmin)
                return;

            var korisnik = _auth.TrenutniKorisnik;

            _akcijaUToku = true;

            try
            {
                var trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Zauzet")
                {
                    await PrikaziPoruku(
                        "Info",
                        "Samo zauzeti termini se mogu završiti.");

                    await UcitajTermine();
                    return;
                }

                var pacijentId = trenutni.PacijentId;

                if (!IstaSesija(korisnik))
                    return;

                string? dijagnoza =
                    await Application.Current!.MainPage!
                        .DisplayPromptAsync(
                            "Završavanje termina",
                            "Unesite dijagnozu i opis intervencije:",
                            "Sačuvaj",
                            "Odustani",
                            placeholder: "Opis obavljenog tretmana...",
                            maxLength: 500,
                            keyboard: Keyboard.Text);

                if (dijagnoza == null ||
                    !IstaSesija(korisnik))
                {
                    return;
                }

                trenutni = await PronadjiTermin(termin);

                if (trenutni == null ||
                    trenutni.Status != "Zauzet" ||
                    trenutni.PacijentId != pacijentId)
                {
                    await PrikaziPoruku(
                        "Info",
                        "Podaci termina su u međuvremenu promijenjeni.");

                    await UcitajTermine();
                    return;
                }

                if (!IstaSesija(korisnik))
                    return;

                trenutni.Status = "Zavrsen";
                trenutni.Dijagnoza = dijagnoza.Trim();

                await _db.AzurirajTerminAsync(trenutni);

                if (!IstaSesija(korisnik))
                    return;

                await UcitajTermine();

                await PrikaziPoruku(
                    "Uspjeh",
                    "Termin je završen i dijagnoza je sačuvana.");
            }
            catch (Exception)
            {
                await PrikaziPoruku(
                    "Greška",
                    "Došlo je do greške prilikom završavanja termina.");
            }
            finally
            {
                _akcijaUToku = false;
            }
        }

        // ==========================================
        // POMOCNE METODE
        // ==========================================

        private async Task<Termin?> PronadjiTermin(Termin termin)
        {
            if (!JeAdmin)
                return null;

            var termini = await _db.SviTerminiAsync();

            return termini.FirstOrDefault(
                t => t.Id == termin.Id);
        }

        private bool IstaSesija(Korisnik? korisnik)
        {
            return korisnik != null &&
                   _auth.TrenutniKorisnik == korisnik &&
                   JeAdmin;
        }

        private async Task PrikaziPoruku(
            string naslov,
            string poruka)
        {
            await Application.Current!.MainPage!
                .DisplayAlert(naslov, poruka, "OK");
        }

        // ==========================================
        // OSVJEZAVANJE PRIKAZA
        // ==========================================

        private void OsvjeziPrikaz()
        {
            OnPropertyChanged(nameof(UkupnoTermina));
            OnPropertyChanged(nameof(SlobodniTermini));
            OnPropertyChanged(nameof(ZauzetiTermini));
            OnPropertyChanged(nameof(ZavrseniTermini));

            OnPropertyChanged(nameof(BrojRezultata));
            OnPropertyChanged(nameof(ImaTermina));
            OnPropertyChanged(nameof(NemaTermina));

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