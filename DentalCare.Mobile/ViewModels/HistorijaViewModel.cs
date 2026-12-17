using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class HistorijaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        public HistorijaViewModel(DatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;
            UcitajHistorijuCommand = new Command(async () => await UcitajHistoriju());
        }

        public ObservableCollection<Termin> ZavrseniTermini { get; } = new();

        // DODANO: Naslov zavisi od uloge korisnika
        public string Naslov => _auth.TrenutniKorisnik?.Uloga == "Pacijent"
            ? "Moja historija posjeta"
            : "Historija svih pacijenata";

        public ICommand UcitajHistorijuCommand { get; }

        public async Task UcitajHistoriju()
        {
            ZavrseniTermini.Clear();
            if (_auth.TrenutniKorisnik == null) return;

            var sviTermini = await _db.SviTerminiAsync();
            var sviKorisnici = await _db.SviKorisniciAsync();

            List<Termin> filtrirani;
            if (_auth.TrenutniKorisnik.Uloga == "Pacijent")
            {
                // Pacijent vidi samo svoje završene termine
                filtrirani = sviTermini
                    .Where(t => t.Status == "Zavrsen" && t.PacijentId == _auth.TrenutniKorisnik.Id)
                    .OrderByDescending(t => t.DatumVrijeme)
                    .ToList();
            }
            else
            {
                // Admin vidi sve završene termine
                filtrirani = sviTermini
                    .Where(t => t.Status == "Zavrsen")
                    .OrderByDescending(t => t.DatumVrijeme)
                    .ToList();
            }

            foreach (var t in filtrirani)
            {
                if (t.PacijentId.HasValue)
                {
                    var pacijent = sviKorisnici.FirstOrDefault(k => k.Id == t.PacijentId.Value);
                    t.ImePacijenta = pacijent?.ImePrezime ?? "";
                }
                ZavrseniTermini.Add(t);
            }

            // Obavijesti UI da se Naslov možda promijenio
            OnPropertyChanged(nameof(Naslov));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}