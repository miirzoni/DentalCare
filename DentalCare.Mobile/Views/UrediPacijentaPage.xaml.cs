using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class UrediPacijentaPage : ContentPage
{
    private readonly UrediPacijentaViewModel _vm;

    private bool _navigacijaUToku;

    public UrediPacijentaPage(
        UrediPacijentaViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_vm.CuvanjeUToku)
        {
            await _vm.UcitajPacijenta(
                _vm.PacijentId);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _vm.NapustiStranicu();
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        if (_navigacijaUToku || _vm.CuvanjeUToku)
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
        if (_vm.CuvanjeUToku || _navigacijaUToku)
            return true;

        return base.OnBackButtonPressed();
    }
}