using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage(RegisterViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private void PrikaziLozinku_Clicked(object sender, EventArgs e)
    {
        LozinkaEntry.IsPassword = !LozinkaEntry.IsPassword;

        PrikaziLozinkuButton.Source =
            LozinkaEntry.IsPassword
                ? "eye.png"
                : "eye_off.png";
    }

    private void PrikaziPotvrdu_Clicked(object sender, EventArgs e)
    {
        PotvrdaLozinkeEntry.IsPassword =
            !PotvrdaLozinkeEntry.IsPassword;

        PrikaziPotvrduButton.Source =
            PotvrdaLozinkeEntry.IsPassword
                ? "eye.png"
                : "eye_off.png";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        LozinkaEntry.IsPassword = true;
        PotvrdaLozinkeEntry.IsPassword = true;

        PrikaziLozinkuButton.Source = "eye.png";
        PrikaziPotvrduButton.Source = "eye.png";
    }
}