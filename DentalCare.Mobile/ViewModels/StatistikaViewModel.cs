using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DentalCare.Mobile.Models;
using DentalCare.Mobile.Services;

namespace DentalCare.Mobile.ViewModels
{
    public class StatistikaViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db;

        public StatistikaViewModel(DatabaseService db)
        {
            _db = db;
            UcitajStatistikuCommand = new Command(async () => await UcitajStatistiku());

            Periodi = new List<string> { "Danas", "Zadnjih 7 dana" };
            OdabraniPeriod = "Danas";
        }

        public List<string> Periodi { get; }

        private string _odabraniPeriod = "Danas";
        public string OdabraniPeriod
        {
            get => _odabraniPeriod;
            set
            {
                _odabraniPeriod = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PrikaziDanas));
                OnPropertyChanged(nameof(PrikaziZadnjih7));
                _ = UcitajStatistiku();
            }
        }

        public bool PrikaziDanas => OdabraniPeriod == "Danas";
        public bool PrikaziZadnjih7 => OdabraniPeriod == "Zadnjih 7 dana";

        // Statistika za danas
        private int _danasnjiTermini;
        public int DanasnjiTermini
        {
            get => _danasnjiTermini;
            set { _danasnjiTermini = value; OnPropertyChanged(); }
        }

        private int _danasnjiPacijenti;
        public int DanasnjiPacijenti
        {
            get => _danasnjiPacijenti;
            set { _danasnjiPacijenti = value; OnPropertyChanged(); }
        }

        private int _danasnjiZavrseni;
        public int DanasnjiZavrseni
        {
            get => _danasnjiZavrseni;
            set { _danasnjiZavrseni = value; OnPropertyChanged(); }
        }

        private int _danasnjiSlobodni;
        public int DanasnjiSlobodni
        {
            get => _danasnjiSlobodni;
            set { _danasnjiSlobodni = value; OnPropertyChanged(); }
        }

        // Statistika za zadnjih 7 dana
        public ObservableCollection<DanStatistika> Zadnjih7Dana { get; } = new();

        public ICommand UcitajStatistikuCommand { get; }

        public async Task UcitajStatistiku()
        {
            var termini = await _db.SviTerminiAsync();
            var pacijenti = await _db.SviPacijentiAsync();

            if (OdabraniPeriod == "Danas")
            {
                var danas = DateTime.Today;
                var danasnji = termini.Where(t => t.DatumVrijeme.Date == danas).ToList();

                DanasnjiTermini = danasnji.Count;
                DanasnjiZavrseni = danasnji.Count(t => t.Status == "Zavrsen");
                DanasnjiSlobodni = danasnji.Count(t => t.Status == "Slobodan");

                // Pacijenti koji imaju termin danas
                DanasnjiPacijenti = danasnji
                    .Where(t => t.PacijentId.HasValue)
                    .Select(t => t.PacijentId.Value)
                    .Distinct()
                    .Count();
            }
            else
            {
                Zadnjih7Dana.Clear();
                for (int i = 6; i >= 0; i--)
                {
                    var datum = DateTime.Today.AddDays(-i);
                    var dnevni = termini.Where(t => t.DatumVrijeme.Date == datum).ToList();

                    Zadnjih7Dana.Add(new DanStatistika
                    {
                        Datum = datum,
                        Termini = dnevni.Count,
                        Zavrseni = dnevni.Count(t => t.Status == "Zavrsen"),
                        Slobodni = dnevni.Count(t => t.Status == "Slobodan"),
                        Pacijenti = dnevni.Where(t => t.PacijentId.HasValue)
                                          .Select(t => t.PacijentId.Value)
                                          .Distinct()
                                          .Count()
                    });
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // Pomoćna klasa za prikaz jednog dana u listi
    public class DanStatistika
    {
        public DateTime Datum { get; set; }
        public int Termini { get; set; }
        public int Zavrseni { get; set; }
        public int Slobodni { get; set; }
        public int Pacijenti { get; set; }
        public string DatumStr => Datum.ToString("dd.MM.yyyy");
    }
}