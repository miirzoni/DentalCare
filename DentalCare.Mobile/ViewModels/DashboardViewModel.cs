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

        public DashboardViewModel(AuthService auth, DatabaseService db)
        {
            _auth = auth;
            _db = db;

            OdjaviCommand = new Command(async () =>
            {
                _auth.Odjavi();
                await Shell.Current.GoToAsync("//LoginPage");
            });

            ProfilCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(ProfilPage)));

            TerminiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(TerminiPage)));

            PacijentiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(PacijentiPage)));

            TretmaniCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(TretmaniPage)));

            StatistikaCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(StatistikaPage)));

            MojiTerminiCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(MojiTerminiPage)));

            ZakaziTerminCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(ZakaziTerminPage)));

            HistorijaCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(HistorijaPage)));

            KreirajTerminCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(KreirajTerminPage)));

            UslugeCommand = new Command(async () =>
                await Shell.Current.GoToAsync(nameof(UslugePage)));

            // Učitaj podsjetnike u pozadini
            Task.Run(async () => await UcitajPodsjetnike());
        }

        public string ImeKorisnika => _auth.TrenutniKorisnik?.ImePrezime ?? "Korisnik";
        public string Uloga => _auth.TrenutniKorisnik?.Uloga ?? "Nepoznato";

        public bool JeAdmin => Uloga == "Stomatolog" || Uloga == "Zubotehnicar";
        public bool JePacijent => Uloga == "Pacijent";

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

        public bool PrikaziPodsjetnikAdmin => !string.IsNullOrWhiteSpace(PodsjetnikAdmin);
        public bool PrikaziPodsjetnikPacijent => !string.IsNullOrWhiteSpace(PodsjetnikPacijent);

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

        private async Task UcitajPodsjetnike()
        {
            if (_auth.TrenutniKorisnik == null) return;

            var sviTermini = await _db.SviTerminiAsync();
            var danas = DateTime.Today;

            if (JeAdmin)
            {
                // Admin – broj zauzetih termina danas
                var danasnji = sviTermini
                    .Where(t => t.DatumVrijeme.Date == danas && t.Status == "Zauzet")
                    .ToList();

                if (danasnji.Count > 0)
                    PodsjetnikAdmin = $"📅 Danas imate {danasnji.Count} termin(a).";
            }
            else if (JePacijent)
            {
                // Pacijent – ima li termin danas
                var mojDanasnji = sviTermini
                    .FirstOrDefault(t => t.DatumVrijeme.Date == danas
                                      && t.PacijentId == _auth.TrenutniKorisnik.Id
                                      && t.Status == "Zauzet");

                if (mojDanasnji != null)
                    PodsjetnikPacijent = $"🦷 Imate termin danas u {mojDanasnji.DatumVrijeme:HH:mm}!";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}