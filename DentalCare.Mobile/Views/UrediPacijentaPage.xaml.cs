using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class UrediPacijentaPage : ContentPage
{
    private readonly UrediPacijentaViewModel _vm;

    public UrediPacijentaPage(UrediPacijentaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Učitaj pacijenta tek kada se stranica pojavi
        await _vm.UcitajPacijenta(_vm.PacijentId);
    }
}