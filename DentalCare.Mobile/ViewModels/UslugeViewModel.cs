using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DentalCare.Mobile.ViewModels
{
    public class UslugeViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<DentalnaUsluga> Usluge { get; } = new()
        {
            new DentalnaUsluga
            {
                Naziv = "Plomba (ispun)",
                Kategorija = "Restaurativna stomatologija",
                Opis = "Sanacija oštećenog zuba i obnavljanje njegove funkcije."
            },

            new DentalnaUsluga
            {
                Naziv = "Vađenje zuba",
                Kategorija = "Oralna hirurgija",
                Opis = "Uklanjanje zuba kada njegovo očuvanje nije moguće."
            },

            new DentalnaUsluga
            {
                Naziv = "Implantat",
                Kategorija = "Implantologija",
                Opis = "Nadoknada korijena izgubljenog zuba dentalnim implantatom."
            },

            new DentalnaUsluga
            {
                Naziv = "Čišćenje kamenca",
                Kategorija = "Preventivna stomatologija",
                Opis = "Uklanjanje zubnog kamenca i naslaga radi očuvanja oralnog zdravlja."
            },

            new DentalnaUsluga
            {
                Naziv = "Liječenje kanala",
                Kategorija = "Endodoncija",
                Opis = "Liječenje unutrašnjosti zuba s ciljem njegovog očuvanja."
            },

            new DentalnaUsluga
            {
                Naziv = "Krunica (kapa)",
                Kategorija = "Dentalna protetika",
                Opis = "Obnavljanje oblika, funkcije i izgleda oštećenog zuba."
            },

            new DentalnaUsluga
            {
                Naziv = "Ortodontska terapija",
                Kategorija = "Ortodoncija",
                Opis = "Ispravljanje položaja zuba i nepravilnosti zagriza."
            },

            new DentalnaUsluga
            {
                Naziv = "Bijeljenje zuba",
                Kategorija = "Estetska stomatologija",
                Opis = "Posvjetljivanje prirodne boje zuba za svjetliji osmijeh."
            }
        };

        public UslugeViewModel()
        {
            Usluge.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(UkupnoUsluga));
            };
        }

        public int UkupnoUsluga => Usluge.Count;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }
    }

    public class DentalnaUsluga
    {
        public string Naziv { get; set; } = string.Empty;

        public string Kategorija { get; set; } = string.Empty;

        public string Opis { get; set; } = string.Empty;
    }
}