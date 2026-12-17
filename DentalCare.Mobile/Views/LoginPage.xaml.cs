using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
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

    protected override void OnAppearing()
    {
        base.OnAppearing();

        LozinkaEntry.IsPassword = true;
        PrikaziLozinkuButton.Source = "eye.png";
    }
}