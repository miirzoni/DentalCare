using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class ProfilPage : ContentPage
{
    private readonly ProfilViewModel _vm;

    public ProfilPage(ProfilViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.UcitajPodatke();
    }
}