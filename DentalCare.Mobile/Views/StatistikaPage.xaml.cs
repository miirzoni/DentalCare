using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class StatistikaPage : ContentPage
{
    private readonly StatistikaViewModel _vm;

    public StatistikaPage(StatistikaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.UcitajStatistiku();
    }
}