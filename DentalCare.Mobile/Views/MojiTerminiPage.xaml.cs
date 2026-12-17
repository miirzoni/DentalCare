using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class MojiTerminiPage : ContentPage
{
    private readonly MojiTerminiViewModel _vm;

    public MojiTerminiPage(MojiTerminiViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _vm.UcitajMojeTermine();
    }

    private async void Nazad_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}