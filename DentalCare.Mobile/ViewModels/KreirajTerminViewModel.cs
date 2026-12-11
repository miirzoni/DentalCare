using System.Collections.ObjectModel;
using System.ComponentModel;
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

        public KreirajTerminViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;

            for (int i = 0; i < 7; i++)
                Datumi.Add(DateTime.Today.AddDays(i));

            GenerisiSlotove();

            // Inicijalno generiši slotove za prvi dan
            DodajSlotCommand = new Command<string>(async (slot) => await DodajSlot(slot));
        }

        public ObservableCollection<DateTime> Datumi { get; } = new();
        public ObservableCollection<string> VremenskiSlotovi { get; } = new();

        private DateTime _odabraniDatum = DateTime.Today;
        public DateTime OdabraniDatum
        {
            get => _odabraniDatum;
            set
            {
                _odabraniDatum = value;
                OnPropertyChanged();
                GenerisiSlotove();
            }
        }

        public ICommand DodajSlotCommand { get; }

        private void GenerisiSlotove()
        {
            VremenskiSlotovi.Clear();
            var pocetak = OdabraniDatum.Date.AddHours(8);
            var kraj = OdabraniDatum.Date.AddHours(16);

            for (var vrijeme = pocetak; vrijeme < kraj; vrijeme = vrijeme.AddMinutes(30))
                VremenskiSlotovi.Add(vrijeme.ToString("HH:mm"));
        }

        private async Task DodajSlot(string slot)
        {
            if (_auth.TrenutniKorisnik == null) return;

            var dt = OdabraniDatum.Date.Add(TimeSpan.Parse(slot));
            int stomatologId = _auth.TrenutniKorisnik.Id;

            // Provjeri da li već postoji termin
            var svi = await _db.SviTerminiAsync();
            if (svi.Any(t => t.StomatologId == stomatologId && t.DatumVrijeme == dt))
            {
                await Application.Current.MainPage.DisplayAlert("Info", "Termin u to vrijeme već postoji.", "OK");
                return;
            }

            var noviTermin = new Termin
            {
                StomatologId = stomatologId,
                PacijentId = null,
                DatumVrijeme = dt,
                Status = "Slobodan",
                Napomena = "",
                Dijagnoza = ""
            };

            await _db.DodajTerminAsync(noviTermin);
            await Application.Current.MainPage.DisplayAlert("Uspjeh", $"Termin {slot} je kreiran.", "OK");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}