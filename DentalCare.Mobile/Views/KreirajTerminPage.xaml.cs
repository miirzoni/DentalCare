using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class KreirajTerminPage : ContentPage
{
    private readonly KreirajTerminViewModel _vm;

    private bool _navigacijaUToku;

    public KreirajTerminPage(KreirajTerminViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _vm.Inicijalizuj();
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        if (_navigacijaUToku || _vm.KreiranjeUToku)
            return;

        _navigacijaUToku = true;

        try
        {
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            _navigacijaUToku = false;
        }
    }
}