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

        public ZakaziTerminViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;
            UcitajSlobodneTermineCommand = new Command(async () => await UcitajSlobodneTermine());
            ZakaziCommand = new Command<Termin>(async (t) => await Zakazi(t));
        }

        public ObservableCollection<Termin> SlobodniTermini { get; } = new();

        public ICommand UcitajSlobodneTermineCommand { get; }
        public ICommand ZakaziCommand { get; }

        public async Task UcitajSlobodneTermine()
        {
            SlobodniTermini.Clear();
            var svi = await _db.SviTerminiAsync();

            // Uzimamo samo slobodne termine koji su u budućnosti
            var lista = svi.Where(t => t.Status == "Slobodan" && t.DatumVrijeme >= DateTime.Now).ToList();

            foreach (var t in lista)
                SlobodniTermini.Add(t);
        }

        private async Task Zakazi(Termin termin)
        {
            if (_auth.TrenutniKorisnik == null) return;

            bool potvrda = await Application.Current.MainPage.DisplayAlert(
                "Potvrda",
                $"Zakazati termin {termin.DatumVrijeme:dd.MM.yyyy} u {termin.DatumVrijeme:HH:mm}?",
                "Da", "Ne");

            if (!potvrda) return;

            termin.PacijentId = _auth.TrenutniKorisnik.Id;
            termin.Status = "Zauzet";
            await _db.AzurirajTerminAsync(termin);

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Termin je uspješno zakazan!", "OK");
            await Shell.Current.GoToAsync(".."); // Vrati se na Dashboard
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}