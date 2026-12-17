using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class TretmaniPage : ContentPage
{
    private readonly TretmaniViewModel _vm;

    public TretmaniPage(TretmaniViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.UcitajPacijente();
    }
}