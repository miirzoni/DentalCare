using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class KreirajTerminViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private bool _kreiranjeUToku;
        private bool _ucitavanjeUToku;
        private bool _rasporedUcitan;
        private int _verzijaUcitavanja;

        private List<Termin> _postojeciTermini = new();

        public KreirajTerminViewModel(
            DatabaseService db,
            AuthService auth)
        {
            _db = db;
            _auth = auth;

            OdaberiDatumCommand = new Command<DatumTermina>(
                async datum =>
                {
                    if (datum == null || _kreiranjeUToku)
                        return;

                    OdabraniDatum = datum.Datum;

                    OsvjeziOdabraniDatum();

                    await UcitajSlotove();
                });

            DodajSlotCommand = new Command<VremenskiSlot>(
                async slot => await DodajSlot(slot));

            OsvjeziCommand = new Command(
                async () =>
                {
                    if (!_kreiranjeUToku)
                        await UcitajSlotove();
                });

            GenerisiDatume();
            GenerisiSlotove();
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

        public ObservableCollection<DatumTermina> Datumi
        { get; } = new();

        public ObservableCollection<VremenskiSlot> VremenskiSlotovi
        { get; } = new();

        // ==========================================
        // ODABRANI DATUM
        // ==========================================

        private DateTime _odabraniDatum = DateTime.Today;

        public DateTime OdabraniDatum
        {
            get => _odabraniDatum;
            private set
            {
                _odabraniDatum = value.Date;

                OnPropertyChanged();

                OnPropertyChanged(
                    nameof(OdabraniDatumTekst));
            }
        }

        public string OdabraniDatumTekst =>
            OdabraniDatum.ToString("dd.MM.yyyy.");

        public string PeriodDatuma =>
            $"{DateTime.Today:dd.MM.} – " +
            $"{DateTime.Today.AddDays(6):dd.MM.yyyy.}";

        // ==========================================
        // STATISTIKA
        // ==========================================

        public int UkupnoSlotova =>
            VremenskiSlotovi.Count;

        public int KreiraniTermini =>
            VremenskiSlotovi.Count(s => s.JeKreiran);

        public int DostupniTermini =>
            VremenskiSlotovi.Count(s => s.JeDostupan);

        public double Popunjenost =>
            UkupnoSlotova > 0
                ? (double)KreiraniTermini / UkupnoSlotova
                : 0;

        public string PopunjenostTekst =>
            $"{Popunjenost:P0}";

        public bool SviTerminiKreirani =>
            _rasporedUcitan &&
            UkupnoSlotova > 0 &&
            KreiraniTermini == UkupnoSlotova;

        // ==========================================
        // STANJE UCITAVANJA
        // ==========================================

        public bool UcitavanjeUToku
        {
            get => _ucitavanjeUToku;
            private set
            {
                _ucitavanjeUToku = value;

                OnPropertyChanged();

                OsvjeziKontrole();
            }
        }

        public bool KreiranjeUToku
        {
            get => _kreiranjeUToku;
            private set
            {
                _kreiranjeUToku = value;

                OnPropertyChanged();

                OsvjeziKontrole();
            }
        }

        public bool ObradaUToku =>
            UcitavanjeUToku || KreiranjeUToku;

        public bool MozeKreirati =>
            JeAdmin &&
            _rasporedUcitan &&
            !ObradaUToku;

        public bool MozeOdabratiDatum =>
            JeAdmin && !KreiranjeUToku;

        public bool MozeOsvjeziti =>
            JeAdmin && !ObradaUToku;

        public bool RasporedUcitan =>
            _rasporedUcitan;

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand OdaberiDatumCommand { get; }

        public ICommand DodajSlotCommand { get; }

        public ICommand OsvjeziCommand { get; }

        // ==========================================
        // INICIJALIZACIJA STRANICE
        // ==========================================

        public async Task Inicijalizuj()
        {
            if (KreiranjeUToku)
                return;

            if (OdabraniDatum < DateTime.Today ||
                OdabraniDatum > DateTime.Today.AddDays(6))
            {
                OdabraniDatum = DateTime.Today;
            }

            GenerisiDatume();

            await UcitajSlotove();
        }

        // ==========================================
        // GENERISANJE DATUMA
        // ==========================================

        private void GenerisiDatume()
        {
            Datumi.Clear();

            for (int i = 0; i < 7; i++)
            {
                var datum = DateTime.Today.AddDays(i);

                Datumi.Add(new DatumTermina
                {
                    Datum = datum,
                    JeOdabran = datum.Date == OdabraniDatum.Date
                });
            }

            OnPropertyChanged(nameof(PeriodDatuma));
        }

        private void OsvjeziOdabraniDatum()
        {
            foreach (var datum in Datumi)
            {
                datum.JeOdabran =
                    datum.Datum.Date == OdabraniDatum.Date;
            }
        }

        // ==========================================
        // GENERISANJE VREMENSKIH SLOTOVA
        // ==========================================

        private void GenerisiSlotove()
        {
            VremenskiSlotovi.Clear();

            var pocetak = OdabraniDatum.Date.AddHours(8);
            var kraj = OdabraniDatum.Date.AddHours(16);

            for (var vrijeme = pocetak;
                 vrijeme < kraj;
                 vrijeme = vrijeme.AddMinutes(30))
            {
                bool postoji = _postojeciTermini.Any(
                    t => t.DatumVrijeme == vrijeme);

                VremenskiSlotovi.Add(new VremenskiSlot
                {
                    DatumVrijeme = vrijeme,
                    JeKreiran = postoji,
                    RasporedUcitan = _rasporedUcitan
                });
            }

            OsvjeziStatistiku();
        }

        // ==========================================
        // UCITAVANJE POSTOJECIH TERMINA
        // ==========================================

        public async Task UcitajSlotove()
        {
            int verzija = ++_verzijaUcitavanja;

            var korisnik = _auth.TrenutniKorisnik;
            var datum = OdabraniDatum.Date;

            _rasporedUcitan = false;

            _postojeciTermini.Clear();

            UcitavanjeUToku = true;

            GenerisiSlotove();

            try
            {
                if (korisnik == null || !JeAdmin)
                    return;

                var sviTermini =
                    await _db.SviTerminiAsync();

                if (verzija != _verzijaUcitavanja ||
                    !IstaSesija(korisnik) ||
                    OdabraniDatum.Date != datum)
                {
                    return;
                }

                _postojeciTermini = sviTermini
                    .Where(t =>
                        t.StomatologId == korisnik.Id &&
                        t.DatumVrijeme.Date == datum)
                    .ToList();

                _rasporedUcitan = true;

                GenerisiSlotove();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja ||
                    !IstaSesija(korisnik))
                {
                    return;
                }

                _rasporedUcitan = false;

                _postojeciTermini.Clear();

                GenerisiSlotove();

                await Application.Current!.MainPage!
                    .DisplayAlert(
                        "Greška",
                        "Nije moguće učitati raspored termina.",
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
        // KREIRANJE TERMINA
        // ==========================================

        private async Task DodajSlot(VremenskiSlot? slot)
        {
            if (slot == null ||
                !MozeKreirati ||
                !slot.JeDostupan)
            {
                return;
            }

            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null)
                return;

            var dt = slot.DatumVrijeme;

            if (dt.Date != OdabraniDatum.Date ||
                dt.Date < DateTime.Today ||
                dt.Date > DateTime.Today.AddDays(6))
            {
                return;
            }

            if (dt.Hour < 8 ||
                dt.Hour >= 16 ||
                (dt.Minute != 0 && dt.Minute != 30))
            {
                return;
            }

            KreiranjeUToku = true;

            try
            {
                // Ponovna provjera u SQLite bazi.

                var svi = await _db.SviTerminiAsync();

                if (!IstaSesija(korisnik))
                    return;

                bool postoji = svi.Any(t =>
                    t.StomatologId == korisnik.Id &&
                    t.DatumVrijeme == dt);

                if (postoji)
                {
                    await UcitajSlotove();

                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Info",
                            "Termin u to vrijeme već postoji.",
                            "OK");

                    return;
                }

                var noviTermin = new Termin
                {
                    StomatologId = korisnik.Id,
                    PacijentId = null,
                    DatumVrijeme = dt,
                    Status = "Slobodan",
                    Napomena = "",
                    Dijagnoza = ""
                };

                await _db.DodajTerminAsync(noviTermin);

                if (!IstaSesija(korisnik))
                    return;

                // Osvjezavanje prikaza nakon kreiranja.

                await UcitajSlotove();

                if (!IstaSesija(korisnik))
                    return;

                await Application.Current!.MainPage!
                    .DisplayAlert(
                        "Uspjeh",
                        $"Termin {dt:dd.MM.yyyy.} u " +
                        $"{dt:HH:mm} je uspješno kreiran.",
                        "OK");
            }
            catch (Exception)
            {
                if (IstaSesija(korisnik))
                {
                    await Application.Current!.MainPage!
                        .DisplayAlert(
                            "Greška",
                            "Došlo je do greške prilikom " +
                            "kreiranja termina.",
                            "OK");
                }
            }
            finally
            {
                KreiranjeUToku = false;
            }
        }

        // ==========================================
        // POMOCNE METODE
        // ==========================================

        private bool IstaSesija(Korisnik? korisnik)
        {
            return korisnik != null &&
                   _auth.TrenutniKorisnik == korisnik &&
                   JeAdmin;
        }

        private void OsvjeziStatistiku()
        {
            OnPropertyChanged(nameof(UkupnoSlotova));
            OnPropertyChanged(nameof(KreiraniTermini));
            OnPropertyChanged(nameof(DostupniTermini));
            OnPropertyChanged(nameof(Popunjenost));
            OnPropertyChanged(nameof(PopunjenostTekst));
            OnPropertyChanged(nameof(SviTerminiKreirani));
            OnPropertyChanged(nameof(RasporedUcitan));
        }

        private void OsvjeziKontrole()
        {
            OnPropertyChanged(nameof(ObradaUToku));
            OnPropertyChanged(nameof(MozeKreirati));
            OnPropertyChanged(nameof(MozeOdabratiDatum));
            OnPropertyChanged(nameof(MozeOsvjeziti));
            OnPropertyChanged(nameof(RasporedUcitan));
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

    // ==========================================
    // POMOCNA KLASA ZA DATUME
    // ==========================================

    public class DatumTermina : INotifyPropertyChanged
    {
        public DateTime Datum { get; set; }

        public string Dan =>
            Datum.DayOfWeek switch
            {
                DayOfWeek.Monday => "Pon",
                DayOfWeek.Tuesday => "Uto",
                DayOfWeek.Wednesday => "Sri",
                DayOfWeek.Thursday => "Čet",
                DayOfWeek.Friday => "Pet",
                DayOfWeek.Saturday => "Sub",
                DayOfWeek.Sunday => "Ned",
                _ => ""
            };

        public string BrojDana =>
            Datum.ToString("dd");

        private bool _jeOdabran;

        public bool JeOdabran
        {
            get => _jeOdabran;
            set
            {
                if (_jeOdabran == value)
                    return;

                _jeOdabran = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(
                        nameof(JeOdabran)));
            }
        }

        public event PropertyChangedEventHandler?
            PropertyChanged;
    }

    // ==========================================
    // POMOCNA KLASA ZA VREMENSKE SLOTOVE
    // ==========================================

    public class VremenskiSlot
    {
        public DateTime DatumVrijeme { get; set; }

        public bool JeKreiran { get; set; }

        public bool RasporedUcitan { get; set; }

        public bool JeDostupan =>
            RasporedUcitan && !JeKreiran;

        public string Vrijeme =>
            DatumVrijeme.ToString("HH:mm");

        public string StatusTekst =>
            !RasporedUcitan
                ? "Nedostupno"
                : JeKreiran
                    ? "Kreirano"
                    : "Kreiraj";

        public string Simbol =>
            !RasporedUcitan
                ? "–"
                : JeKreiran
                    ? "✓"
                    : "+";
    }
}