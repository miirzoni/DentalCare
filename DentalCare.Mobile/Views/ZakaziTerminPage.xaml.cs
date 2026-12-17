using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class ZakaziTerminPage : ContentPage
{
    private readonly ZakaziTerminViewModel _vm;

    private bool _navigacijaUToku;

    public ZakaziTerminPage(ZakaziTerminViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_vm.ZakazivanjeUToku)
            await _vm.UcitajSlobodneTermine();
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        if (_navigacijaUToku || _vm.ObradaUToku)
            return;

        _navigacijaUToku = true;

        try
        {
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlert(
                "Greška",
                "Nije moguće vratiti se na prethodnu stranicu.",
                "OK");
        }
        finally
        {
            _navigacijaUToku = false;
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (_vm.ZakazivanjeUToku || _navigacijaUToku)
            return true;

        return base.OnBackButtonPressed();
    }
}