using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class MojiTerminiViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        public MojiTerminiViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;
            UcitajMojeTermineCommand = new Command(async () => await UcitajMojeTermine());
            OtkaziTerminCommand = new Command<Termin>(async (t) => await OtkaziTermin(t));
        }

        public ObservableCollection<Termin> MojiTermini { get; } = new();

        public ICommand UcitajMojeTermineCommand { get; }
        public ICommand OtkaziTerminCommand { get; }

        public async Task UcitajMojeTermine()
        {
            MojiTermini.Clear();
            if (_auth.TrenutniKorisnik == null) return;

            var lista = await _db.TerminiPacijentaAsync(_auth.TrenutniKorisnik.Id);
            foreach (var t in lista)
                MojiTermini.Add(t);
        }

        private async Task OtkaziTermin(Termin termin)
        {
            if (termin.Status == "Zavrsen")
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Ne možete otkazati završen termin.", "OK");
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

            await Application.Current.MainPage.DisplayAlert("Uspjeh", "Termin je otkazan.", "OK");
            await UcitajMojeTermine();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}