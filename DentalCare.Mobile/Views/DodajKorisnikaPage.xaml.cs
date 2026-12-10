using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class DodajKorisnikaPage : ContentPage
{
    public DodajKorisnikaPage(DodajKorisnikaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}