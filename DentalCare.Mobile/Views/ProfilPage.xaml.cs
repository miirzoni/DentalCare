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

        SakrijLozinke();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        SakrijLozinke();
    }

    // POVRATAK

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // TRENUTNA LOZINKA

    private void PrikaziTrenutnuLozinku_Clicked(
        object sender, EventArgs e)
    {
        TrenutnaLozinkaEntry.IsPassword =
            !TrenutnaLozinkaEntry.IsPassword;

        TrenutnaLozinkaButton.Source =
            TrenutnaLozinkaEntry.IsPassword
                ? "eye.png"
                : "eye_off.png";
    }

    // NOVA LOZINKA

    private void PrikaziNovuLozinku_Clicked(
        object sender, EventArgs e)
    {
        NovaLozinkaEntry.IsPassword =
            !NovaLozinkaEntry.IsPassword;

        NovaLozinkaButton.Source =
            NovaLozinkaEntry.IsPassword
                ? "eye.png"
                : "eye_off.png";
    }

    // POTVRDA LOZINKE

    private void PrikaziPotvrduLozinke_Clicked(
        object sender, EventArgs e)
    {
        PotvrdaLozinkeEntry.IsPassword =
            !PotvrdaLozinkeEntry.IsPassword;

        PotvrdaLozinkeButton.Source =
            PotvrdaLozinkeEntry.IsPassword
                ? "eye.png"
                : "eye_off.png";
    }

    // RESET PRIKAZA LOZINKI

    private void SakrijLozinke()
    {
        TrenutnaLozinkaEntry.IsPassword = true;
        NovaLozinkaEntry.IsPassword = true;
        PotvrdaLozinkeEntry.IsPassword = true;

        TrenutnaLozinkaButton.Source = "eye.png";
        NovaLozinkaButton.Source = "eye.png";
        PotvrdaLozinkeButton.Source = "eye.png";
    }
}