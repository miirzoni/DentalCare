using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class PacijentiPage : ContentPage
{
    private readonly PacijentiViewModel _vm;

    public PacijentiPage(PacijentiViewModel vm)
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

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}