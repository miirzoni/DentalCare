using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Services;
using DentalCare.Mobile.Views;

namespace DentalCare.Mobile.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _auth;
        private readonly DatabaseService _db;

        private bool _navigacijaUToku;
        private int _verzijaPodsjetnika;

        public DashboardViewModel(AuthService auth, DatabaseService db)
        {
            _auth = auth;
            _db = db;

            OdjaviCommand = new Command(async () =>
            {
                if (_navigacijaUToku)
                    return;

                _navigacijaUToku = true;

                try
                {
                    _auth.Odjavi();

                    _verzijaPodsjetnika++;

                    PodsjetnikAdmin = string.Empty;
                    PodsjetnikPacijent = string.Empty;

                    await Shell.Current.GoToAsync("//LoginPage");
                }
                finally
                {
                    _navigacijaUToku = false;
                }
            });

            ProfilCommand = new Command(async () =>
                await NavigirajAsync(nameof(ProfilPage)));

            TerminiCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(TerminiPage),
                    zahtijevaAdmina: true));

            PacijentiCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(PacijentiPage),
                    zahtijevaAdmina: true));

            TretmaniCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(TretmaniPage),
                    zahtijevaAdmina: true));

            StatistikaCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(StatistikaPage),
                    zahtijevaAdmina: true));

            MojiTerminiCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(MojiTerminiPage),
                    zahtijevaPacijenta: true));

            ZakaziTerminCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(ZakaziTerminPage),
                    zahtijevaPacijenta: true));

            // Historija je dostupna svim prijavljenim korisnicima.

            HistorijaCommand = new Command(async () =>
                await NavigirajAsync(nameof(HistorijaPage)));

            KreirajTerminCommand = new Command(async () =>
                await NavigirajAsync(
                    nameof(KreirajTerminPage),
                    zahtijevaAdmina: true));

            UslugeCommand = new Command(async () =>
                await NavigirajAsync(nameof(UslugePage)));
        }

        // ==========================================
        // PODACI O KORISNIKU
        // ==========================================

        public string ImeKorisnika =>
            _auth.TrenutniKorisnik?.ImePrezime ?? "Korisnik";

        public string Uloga =>
            _auth.TrenutniKorisnik?.Uloga ?? "Nepoznato";

        public bool JeAdmin =>
            Uloga == "Stomatolog" || Uloga == "Zubotehnicar";

        public bool JePacijent =>
            Uloga == "Pacijent";

        // ==========================================
        // PODSJETNICI
        // ==========================================

        private string _podsjetnikAdmin = string.Empty;

        public string PodsjetnikAdmin
        {
            get => _podsjetnikAdmin;
            set
            {
                _podsjetnikAdmin = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PrikaziPodsjetnikAdmin));
            }
        }

        private string _podsjetnikPacijent = string.Empty;

        public string PodsjetnikPacijent
        {
            get => _podsjetnikPacijent;
            set
            {
                _podsjetnikPacijent = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PrikaziPodsjetnikPacijent));
            }
        }

        public bool PrikaziPodsjetnikAdmin =>
            JeAdmin &&
            !string.IsNullOrWhiteSpace(PodsjetnikAdmin);

        public bool PrikaziPodsjetnikPacijent =>
            JePacijent &&
            !string.IsNullOrWhiteSpace(PodsjetnikPacijent);

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand OdjaviCommand { get; }
        public ICommand ProfilCommand { get; }
        public ICommand TerminiCommand { get; }
        public ICommand PacijentiCommand { get; }
        public ICommand TretmaniCommand { get; }
        public ICommand StatistikaCommand { get; }
        public ICommand MojiTerminiCommand { get; }
        public ICommand ZakaziTerminCommand { get; }
        public ICommand HistorijaCommand { get; }
        public ICommand KreirajTerminCommand { get; }
        public ICommand UslugeCommand { get; }

        // ==========================================
        // KONTROLA PRISTUPA I NAVIGACIJE
        // ==========================================

        private async Task NavigirajAsync(
            string ruta,
            bool zahtijevaAdmina = false,
            bool zahtijevaPacijenta = false)
        {
            if (_navigacijaUToku)
                return;

            _navigacijaUToku = true;

            try
            {
                if (_auth.TrenutniKorisnik == null)
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                    return;
                }

                if ((!JeAdmin && !JePacijent) ||
                    (zahtijevaAdmina && !JeAdmin) ||
                    (zahtijevaPacijenta && !JePacijent))
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Pristup odbijen",
                        "Nemate dozvolu za pristup ovoj stranici.",
                        "OK");

                    return;
                }

                await Shell.Current.GoToAsync(ruta);
            }
            catch (Exception)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Greška",
                    "Nije moguće otvoriti stranicu.",
                    "OK");
            }
            finally
            {
                _navigacijaUToku = false;
            }
        }

        // ==========================================
        // OSVJEZAVANJE PODSJETNIKA
        // ==========================================

        public async Task UcitajPodsjetnike()
        {
            int verzija = ++_verzijaPodsjetnika;

            var korisnik = _auth.TrenutniKorisnik;

            // Osvjezavanje podataka o prijavljenom korisniku.

            OnPropertyChanged(nameof(ImeKorisnika));
            OnPropertyChanged(nameof(Uloga));
            OnPropertyChanged(nameof(JeAdmin));
            OnPropertyChanged(nameof(JePacijent));

            // Uklanjanje prethodnih podsjetnika.

            PodsjetnikAdmin = string.Empty;
            PodsjetnikPacijent = string.Empty;

            if (korisnik == null)
                return;

            try
            {
                // ==================================
                // PODSJETNIK ZA OSOBLJE
                // ==================================

                if (JeAdmin)
                {
                    var sviTermini = await _db.SviTerminiAsync();

                    if (_auth.TrenutniKorisnik != korisnik ||
                        verzija != _verzijaPodsjetnika)
                        return;

                    var danas = DateTime.Today;

                    var brojTermina = sviTermini.Count(t =>
                        t.DatumVrijeme.Date == danas &&
                        t.Status == "Zauzet");

                    PodsjetnikAdmin = brojTermina > 0
                        ? $"Danas imate {brojTermina} termin(a)."
                        : string.Empty;
                }

                // ==================================
                // PODSJETNIK ZA PACIJENTA
                // ==================================

                else if (JePacijent)
                {
                    var mojiTermini =
                        await _db.TerminiPacijentaAsync(korisnik.Id);

                    if (_auth.TrenutniKorisnik != korisnik ||
                        verzija != _verzijaPodsjetnika)
                        return;

                    var sada = DateTime.Now;
                    var danas = sada.Date;
                    var sutra = danas.AddDays(1);

                    // Pronalazak najblizeg predstojeceg termina.

                    var najbliziTermin = mojiTermini
                        .Where(t =>
                            t.PacijentId == korisnik.Id &&
                            t.Status == "Zauzet" &&
                            t.DatumVrijeme >= sada)
                        .OrderBy(t => t.DatumVrijeme)
                        .FirstOrDefault();

                    // Pacijent nema predstojećih termina.

                    if (najbliziTermin == null)
                    {
                        PodsjetnikPacijent = string.Empty;
                        return;
                    }

                    var datumTermina =
                        najbliziTermin.DatumVrijeme;

                    // Termin je danas.

                    if (datumTermina.Date == danas)
                    {
                        PodsjetnikPacijent =
                            $"Danas imate termin u {datumTermina:HH:mm} h!";
                    }

                    // Termin je sutra.

                    else if (datumTermina.Date == sutra)
                    {
                        PodsjetnikPacijent =
                            $"Sutra imate termin u {datumTermina:HH:mm} h!";
                    }

                    // Termin je neki drugi dan.

                    else
                    {
                        PodsjetnikPacijent =
                            $"Imate zakazan termin {datumTermina:dd.MM.yyyy.} " +
                            $"u {datumTermina:HH:mm} h.";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Greška pri učitavanju podsjetnika: {ex.Message}");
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
}