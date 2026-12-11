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

        public TerminiViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;
            UcitajTermineCommand = new Command(async () => await UcitajTermine());
            DodijeliTerminCommand = new Command<Termin>(async (t) => await DodijeliTermin(t));
            ObrisiTerminCommand = new Command<Termin>(async (t) => await ObrisiTermin(t));
            OtkaziTerminCommand = new Command<Termin>(async (t) => await OtkaziTermin(t));
            ZavrsiTerminCommand = new Command<Termin>(async (t) => await ZavrsiTermin(t)); // DODANO
        }

        public ObservableCollection<Termin> Termini { get; } = new();
        public ObservableCollection<Korisnik> Pacijenti { get; } = new();

        public ICommand UcitajTermineCommand { get; }
        public ICommand DodijeliTerminCommand { get; }
        public ICommand ObrisiTerminCommand { get; }
        public ICommand OtkaziTerminCommand { get; }
        public ICommand ZavrsiTerminCommand { get; } // DODANO

        public async Task UcitajTermine()
        {
            Termini.Clear();
            var sviTermini = await _db.SviTerminiAsync();
            var sviKorisnici = await _db.SviKorisniciAsync();

            // Popuni listu pacijenata za dodjelu (samo ako je admin)
            Pacijenti.Clear();
            if (_auth.TrenutniKorisnik?.Uloga != "Pacijent")
            {
                var pacijenti = sviKorisnici.Where(k => k.Uloga == "Pacijent").ToList();
                foreach (var p in pacijenti)
                    Pacijenti.Add(p);
            }

            // Poveži termine sa imenima pacijenata
            foreach (var t in sviTermini)
            {
                if (t.PacijentId.HasValue)
                {
                    var pacijent = sviKorisnici.FirstOrDefault(k => k.Id == t.PacijentId.Value);
                    t.ImePacijenta = pacijent?.ImePrezime ?? "";
                }
                Termini.Add(t);
            }
        }

        private async Task DodijeliTermin(Termin termin)
        {
            if (_auth.TrenutniKorisnik == null) return;
            if (termin.Status != "Slobodan")
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Ovaj termin je već zauzet.", "OK");
                return;
            }

            var imenaPacijenata = Pacijenti.Select(p => p.ImePrezime).ToArray();
            var odabranoIme = await Application.Current.MainPage.DisplayActionSheet(
                "Odaberi pacijenta za termin", "Otkaži", null, imenaPacijenata);

            if (string.IsNullOrEmpty(odabranoIme) || odabranoIme == "Otkaži") return;

            var odabraniPacijent = Pacijenti.FirstOrDefault(p => p.ImePrezime == odabranoIme);
            if (odabraniPacijent == null) return;

            termin.PacijentId = odabraniPacijent.Id;
            termin.Status = "Zauzet";
            await _db.AzurirajTerminAsync(termin);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", $"Termin dodijeljen pacijentu {odabraniPacijent.ImePrezime}.", "OK");
            await UcitajTermine();
        }

        private async Task ObrisiTermin(Termin termin)
        {
            if (termin.Status != "Slobodan")
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Ne možete obrisati termin koji je već zauzet.", "OK");
                return;
            }

            bool potvrda = await Application.Current.MainPage.DisplayAlert(
                "Brisanje",
                $"Obrisati termin {termin.DatumVrijeme:dd.MM.yyyy HH:mm}?",
                "Da", "Ne");

            if (!potvrda) return;

            await _db.ObrisiTerminAsync(termin);
            await UcitajTermine();
        }

        private async Task OtkaziTermin(Termin termin)
        {
            if (termin.Status != "Zauzet")
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Samo zauzeti termini se mogu otkazati.", "OK");
                return;
            }

            bool potvrda = await Application.Current.MainPage.DisplayAlert(
                "Otkazivanje",
                $"Otkazati termin {termin.DatumVrijeme:dd.MM.yyyy HH:mm}?",
                "Da", "Ne");

            if (!potvrda) return;

            termin.PacijentId = null;
            termin.Status = "Slobodan";
            await _db.AzurirajTerminAsync(termin);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Termin je otkazan i ponovo je slobodan.", "OK");
            await UcitajTermine();
        }

        // DODANO: Završavanje termina
        private async Task ZavrsiTermin(Termin termin)
        {
            if (termin.Status != "Zauzet")
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Samo zauzeti termini se mogu završiti.", "OK");
                return;
            }

            bool potvrda = await Application.Current.MainPage.DisplayAlert(
                "Završavanje",
                $"Označiti termin {termin.DatumVrijeme:dd.MM.yyyy HH:mm} kao završen?",
                "Da", "Ne");

            if (!potvrda) return;

            termin.Status = "Zavrsen";
            await _db.AzurirajTerminAsync(termin);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Termin je označen kao završen.", "OK");
            await UcitajTermine();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}