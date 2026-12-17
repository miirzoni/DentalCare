using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    [QueryProperty(nameof(PacijentId), "pacijentId")]
    public class UrediPacijentaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        private Korisnik? _pacijent;

        private bool _cuvanjeUToku;
        private bool _ucitavanjeUToku;

        private int _verzijaUcitavanja;

        public UrediPacijentaViewModel(
            DatabaseService db,
            AuthService auth)
        {
            _db = db;
            _auth = auth;

            SacuvajCommand = new Command(
                async () => await Sacuvaj());

            OdaberiStatusCommand = new Command<string>(
                status =>
                {
                    if (!MozeUredjivati)
                        return;

                    if (StatusiLijecenja.Contains(status))
                        StatusLijecenja = status;
                });
        }

        public int PacijentId { get; set; }

        // ==========================================
        // KONTROLA PRISTUPA
        // ==========================================

        public bool JeAdmin =>
            _auth.TrenutniKorisnik?.Uloga == "Stomatolog" ||
            _auth.TrenutniKorisnik?.Uloga == "Zubotehnicar";

        // ==========================================
        // LICNI PODACI
        // ==========================================

        private string _imePrezime = string.Empty;

        public string ImePrezime
        {
            get => _imePrezime;
            set
            {
                _imePrezime = value ?? string.Empty;

                OnPropertyChanged();
                OnPropertyChanged(nameof(ImeProfila));
            }
        }

        public string ImeProfila =>
            string.IsNullOrWhiteSpace(ImePrezime)
                ? "Pacijent"
                : ImePrezime;

        private string _email = string.Empty;

        public string Email
        {
            get => _email;
            set
            {
                _email = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        private string _telefon = string.Empty;

        public string Telefon
        {
            get => _telefon;
            set
            {
                _telefon = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        // ==========================================
        // STATUS LIJECENJA
        // ==========================================

        public string[] StatusiLijecenja { get; } =
        {
            "Ceka",
            "U procesu",
            "Zavrsen"
        };

        private string _statusLijecenja = "Ceka";

        public string StatusLijecenja
        {
            get => _statusLijecenja;
            set
            {
                if (_statusLijecenja == value)
                    return;

                _statusLijecenja = value;

                OnPropertyChanged();

                OnPropertyChanged(nameof(StatusCeka));
                OnPropertyChanged(nameof(StatusUProcesu));
                OnPropertyChanged(nameof(StatusZavrsen));
                OnPropertyChanged(nameof(PrikazStatusa));
            }
        }

        public bool StatusCeka =>
            StatusLijecenja == "Ceka";

        public bool StatusUProcesu =>
            StatusLijecenja == "U procesu";

        public bool StatusZavrsen =>
            StatusLijecenja == "Zavrsen";

        public string PrikazStatusa =>
            StatusLijecenja switch
            {
                "Ceka" => "Čeka",
                "U procesu" => "U procesu",
                "Zavrsen" => "Završen",
                _ => "Nepoznat status"
            };

        // ==========================================
        // DIJAGNOZA
        // ==========================================

        private string _dijagnoza = string.Empty;

        public string Dijagnoza
        {
            get => _dijagnoza;
            set
            {
                _dijagnoza = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        // ==========================================
        // STANJE STRANICE
        // ==========================================

        public bool PacijentUcitan =>
            _pacijent != null && JeAdmin;

        public bool PacijentNijeUcitan =>
            !PacijentUcitan && !UcitavanjeUToku;

        public bool UcitavanjeUToku
        {
            get => _ucitavanjeUToku;
            private set
            {
                _ucitavanjeUToku = value;

                OnPropertyChanged();
                OsvjeziStanje();
            }
        }

        public bool CuvanjeUToku
        {
            get => _cuvanjeUToku;
            private set
            {
                _cuvanjeUToku = value;

                OnPropertyChanged();
                OsvjeziStanje();
            }
        }

        public bool ObradaUToku =>
            UcitavanjeUToku || CuvanjeUToku;

        public bool MozeUredjivati =>
            PacijentUcitan && !ObradaUToku;

        public bool MozeOdustati =>
            !CuvanjeUToku;

        public string TekstDugmeta =>
            CuvanjeUToku
                ? "Čuvanje izmjena..."
                : "Sačuvaj izmjene";

        public string PorukaObrade =>
            CuvanjeUToku
                ? "Čuvanje podataka pacijenta..."
                : "Učitavanje podataka pacijenta...";

        // ==========================================
        // KOMANDE
        // ==========================================

        public ICommand SacuvajCommand { get; }

        public ICommand OdaberiStatusCommand { get; }

        // ==========================================
        // UCITAVANJE PACIJENTA
        // ==========================================

        public async Task UcitajPacijenta(int id)
        {
            if (CuvanjeUToku)
                return;

            int verzija = ++_verzijaUcitavanja;

            var korisnik = _auth.TrenutniKorisnik;

            UcitavanjeUToku = true;

            OcistiPodatke();

            try
            {
                if (korisnik == null || !JeAdmin)
                    return;

                if (id <= 0)
                    return;

                var pacijent =
                    await _db.KorisnikPoIdAsync(id);

                if (verzija != _verzijaUcitavanja ||
                    !IstaSesija(korisnik))
                {
                    return;
                }

                if (pacijent == null ||
                    pacijent.Uloga != "Pacijent")
                {
                    await PrikaziPoruku(
                        "Pacijent nije pronađen",
                        "Odabrani pacijent više nije dostupan.");

                    return;
                }

                _pacijent = pacijent;

                ImePrezime = pacijent.ImePrezime;
                Email = pacijent.Email;
                Telefon = pacijent.Telefon;

                StatusLijecenja =
                    pacijent.StatusLijecenja ?? string.Empty;

                Dijagnoza = pacijent.Dijagnoza;

                OsvjeziStanje();
            }
            catch (Exception)
            {
                if (verzija != _verzijaUcitavanja ||
                    !IstaSesija(korisnik))
                {
                    return;
                }

                OcistiPodatke();

                await PrikaziPoruku(
                    "Greška",
                    "Nije moguće učitati podatke pacijenta.");
            }
            finally
            {
                if (verzija == _verzijaUcitavanja)
                {
                    UcitavanjeUToku = false;
                    OsvjeziStanje();
                }
            }
        }

        // ==========================================
        // CUVANJE IZMJENA
        // ==========================================

        private async Task Sacuvaj()
        {
            if (!MozeUredjivati || _pacijent == null)
                return;

            var korisnik = _auth.TrenutniKorisnik;

            if (korisnik == null)
                return;

            int id = _pacijent.Id;

            CuvanjeUToku = true;

            bool izmjeneSacuvane = false;

            try
            {
                string ime = ImePrezime.Trim();
                string email = Email.Trim();
                string telefon = Telefon.Trim();
                string status = StatusLijecenja;
                string dijagnoza = Dijagnoza.Trim();

                // VALIDACIJA OBAVEZNIH POLJA

                if (string.IsNullOrWhiteSpace(ime) ||
                    string.IsNullOrWhiteSpace(email))
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Ime i prezime i email su obavezni.");

                    return;
                }

                // VALIDACIJA STATUSA

                if (!StatusiLijecenja.Contains(status))
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Odaberite ispravan status liječenja.");

                    return;
                }

                // PROVJERA EMAILA

                var postojeci =
                    await _db.KorisnikPoEmailAsync(email);

                if (!IstaSesija(korisnik))
                    return;

                if (postojeci != null &&
                    postojeci.Id != id)
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Korisnik s tim emailom već postoji.");

                    return;
                }

                // PONOVNO UCITAVANJE PACIJENTA

                var pacijent =
                    await _db.KorisnikPoIdAsync(id);

                if (!IstaSesija(korisnik))
                    return;

                if (pacijent == null ||
                    pacijent.Uloga != "Pacijent")
                {
                    OcistiPodatke();

                    await PrikaziPoruku(
                        "Greška",
                        "Pacijent više nije dostupan.");

                    return;
                }

                // AZURIRANJE PODATAKA

                pacijent.ImePrezime = ime;
                pacijent.Email = email;
                pacijent.Telefon = telefon;
                pacijent.StatusLijecenja = status;
                pacijent.Dijagnoza = dijagnoza;

                await _db.AzurirajKorisnikaAsync(pacijent);

                izmjeneSacuvane = true;

                if (!IstaSesija(korisnik))
                {
                    OcistiPodatke();
                    return;
                }

                _pacijent = pacijent;

                ImePrezime = ime;
                Email = email;
                Telefon = telefon;
                Dijagnoza = dijagnoza;

                await PrikaziPoruku(
                    "Uspješno ažurirano",
                    $"Podaci pacijenta {ime} " +
                    "uspješno su ažurirani.");

                if (IstaSesija(korisnik))
                    await Shell.Current.GoToAsync("..");
            }
            catch (Exception)
            {
                if (!IstaSesija(korisnik))
                    return;

                if (izmjeneSacuvane)
                {
                    await PrikaziPoruku(
                        "Informacija",
                        "Izmjene su sačuvane, ali završetak " +
                        "navigacije nije uspio.");
                }
                else
                {
                    await PrikaziPoruku(
                        "Greška",
                        "Došlo je do greške prilikom " +
                        "čuvanja podataka pacijenta.");
                }
            }
            finally
            {
                CuvanjeUToku = false;
            }
        }

        // ==========================================
        // CISCENJE PODATAKA
        // ==========================================

        public void NapustiStranicu()
        {
            _verzijaUcitavanja++;

            UcitavanjeUToku = false;

            if (!CuvanjeUToku)
                OcistiPodatke();
        }

        private void OcistiPodatke()
        {
            _pacijent = null;

            ImePrezime = string.Empty;
            Email = string.Empty;
            Telefon = string.Empty;
            StatusLijecenja = "Ceka";
            Dijagnoza = string.Empty;

            OsvjeziStanje();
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

        private void OsvjeziStanje()
        {
            OnPropertyChanged(nameof(JeAdmin));
            OnPropertyChanged(nameof(PacijentUcitan));
            OnPropertyChanged(nameof(PacijentNijeUcitan));
            OnPropertyChanged(nameof(ObradaUToku));
            OnPropertyChanged(nameof(MozeUredjivati));
            OnPropertyChanged(nameof(MozeOdustati));
            OnPropertyChanged(nameof(TekstDugmeta));
            OnPropertyChanged(nameof(PorukaObrade));
        }

        private async Task PrikaziPoruku(
            string naslov,
            string poruka)
        {
            await Application.Current!.MainPage!
                .DisplayAlert(naslov, poruka, "OK");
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