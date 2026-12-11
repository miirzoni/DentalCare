using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class ZakaziTerminPage : ContentPage
{
    private readonly ZakaziTerminViewModel _vm;

    public ZakaziTerminPage(ZakaziTerminViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.UcitajSlobodneTermine();
    }
}