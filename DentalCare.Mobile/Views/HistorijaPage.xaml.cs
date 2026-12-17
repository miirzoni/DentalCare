using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class HistorijaPage : ContentPage
{
    private readonly HistorijaViewModel _vm;

    public HistorijaPage(HistorijaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.UcitajHistoriju();
    }
}