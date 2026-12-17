using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DentalCare.Mobile.ViewModels
{
    public class UslugeViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<string> Usluge { get; } = new()
        {
            "🦷 Plomba (ispun)",
            "🦷 Vađenje zuba",
            "🦷 Implantat",
            "🦷 Čišćenje kamenca",
            "🦷 Liječenje kanala",
            "🦷 Krunica (kapa)",
            "🦷 Ortodontska terapija",
            "🦷 Bijeljenje zuba"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}