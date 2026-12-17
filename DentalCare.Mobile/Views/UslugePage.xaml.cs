using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class UslugePage : ContentPage
{
    public UslugePage(UslugeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}