using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class DodajKorisnikaPage : ContentPage
{
    private readonly DodajKorisnikaViewModel _vm;

    private bool _navigacijaUToku;

    public DodajKorisnikaPage(
        DodajKorisnikaViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

        _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _vm.Inicijalizuj();

        SakrijLozinku();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        SakrijLozinku();

        if (!_vm.CuvanjeUToku)
        {
            _vm.OcistiFormu();
        }
    }

    private void PrikaziLozinku_Clicked(
        object sender, EventArgs e)
    {
        if (_vm.CuvanjeUToku)
            return;

        LozinkaEntry.IsPassword =
            !LozinkaEntry.IsPassword;

        LozinkaEyeButton.Source =
            LozinkaEntry.IsPassword
                ? "eye.png"
                : "eye_off.png";
    }

    private void SakrijLozinku()
    {
        LozinkaEntry.IsPassword = true;

        LozinkaEyeButton.Source = "eye.png";
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        if (_navigacijaUToku || _vm.CuvanjeUToku)
            return;

        _navigacijaUToku = true;

        try
        {
            SakrijLozinku();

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

        SakrijLozinku();

        return base.OnBackButtonPressed();
    }
}