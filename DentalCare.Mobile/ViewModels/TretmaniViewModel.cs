using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class TretmaniViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;

        public TretmaniViewModel(DatabaseService db)
        {
            _db = db;
            UcitajPacijenteCommand = new Command(async () => await UcitajPacijente());
            PrikaziKartonCommand = new Command<Korisnik>(async (p) => await PrikaziKarton(p));
        }

        public ObservableCollection<Korisnik> Pacijenti { get; } = new();

        public ICommand UcitajPacijenteCommand { get; }
        public ICommand PrikaziKartonCommand { get; }

        public async Task UcitajPacijente()
        {
            Pacijenti.Clear();
            var sviKorisnici = await _db.SviKorisniciAsync();
            var sviTermini = await _db.SviTerminiAsync();

            // Uzimamo samo pacijente koji imaju bar jedan završen termin
            var pacijentiSaTretmanima = sviKorisnici
                .Where(k => k.Uloga == "Pacijent" &&
                            sviTermini.Any(t => t.PacijentId == k.Id && t.Status == "Zavrsen"))
                .OrderBy(k => k.ImePrezime)
                .ToList();

            foreach (var p in pacijentiSaTretmanima)
                Pacijenti.Add(p);
        }

        private async Task PrikaziKarton(Korisnik pacijent)
        {
            var sviTermini = await _db.SviTerminiAsync();
            var tretmani = sviTermini
                .Where(t => t.PacijentId == pacijent.Id && t.Status == "Zavrsen")
                .OrderByDescending(t => t.DatumVrijeme)
                .ToList();

            if (tretmani.Count == 0)
            {
                await Application.Current.MainPage.DisplayAlert("Karton pacijenta",
                    $"{pacijent.ImePrezime} nema završenih tretmana.", "OK");
                return;
            }

            var opis = $"Historija tretmana za {pacijent.ImePrezime}:\n\n";
            foreach (var t in tretmani)
            {
                opis += $"📅 {t.DatumVrijeme:dd.MM.yyyy HH:mm}\n";
                if (!string.IsNullOrWhiteSpace(t.Dijagnoza))
                    opis += $"   Dijagnoza: {t.Dijagnoza}\n";
                opis += "\n";
            }

            await Application.Current.MainPage.DisplayAlert("Karton pacijenta", opis, "OK");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}