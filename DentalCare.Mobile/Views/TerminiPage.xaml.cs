using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class TerminiPage : ContentPage
{
    private readonly TerminiViewModel _vm;

    public TerminiPage(TerminiViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _vm.UcitajTermine();
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}