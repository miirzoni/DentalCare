using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class UslugePage : ContentPage
{
    private bool _navigacijaUToku;

    public UslugePage(UslugeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        await Navigiraj("..");
    }

    private async void ZakaziTermin_Clicked(
        object sender, EventArgs e)
    {
        await Navigiraj("ZakaziTerminPage");
    }

    private async Task Navigiraj(string ruta)
    {
        if (_navigacijaUToku)
            return;

        _navigacijaUToku = true;

        try
        {
            await Shell.Current.GoToAsync(ruta);
        }
        catch (Exception)
        {
            await DisplayAlert(
                "Greška",
                "Nije moguće otvoriti traženu stranicu.",
                "OK");
        }
        finally
        {
            _navigacijaUToku = false;
        }
    }
}