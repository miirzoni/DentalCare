using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class KreirajTerminPage : ContentPage
{
    public KreirajTerminPage(KreirajTerminViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}