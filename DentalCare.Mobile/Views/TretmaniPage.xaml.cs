using System.ComponentModel;
using DentalCare.Mobile.ViewModels;

namespace DentalCare.Mobile.Views;

public partial class TretmaniPage : ContentPage
{
    private readonly TretmaniViewModel _vm;

    public TretmaniPage(TretmaniViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _vm.PropertyChanged -= Vm_PropertyChanged;
        _vm.PropertyChanged += Vm_PropertyChanged;

        await _vm.UcitajPacijente();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _vm.PropertyChanged -= Vm_PropertyChanged;
    }

    // ==========================================
    // POVRATAK
    // ==========================================

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        if (_vm.PrikaziDetalje)
        {
            _vm.ZatvoriKarton();
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    // ==========================================
    // SISTEMSKO DUGME ZA POVRATAK
    // ==========================================

    protected override bool OnBackButtonPressed()
    {
        if (_vm.PrikaziDetalje)
        {
            _vm.ZatvoriKarton();
            return true;
        }

        return base.OnBackButtonPressed();
    }

    // ==========================================
    // POZICIJA SKROLANJA KARTONA
    // ==========================================

    private void Vm_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName ==
            nameof(TretmaniViewModel.PrikaziDetalje) &&
            _vm.PrikaziDetalje &&
            _vm.TretmaniPacijenta.Count > 0)
        {
            Dispatcher.Dispatch(() =>
            {
                if (_vm.PrikaziDetalje &&
                    _vm.TretmaniPacijenta.Count > 0)
                {
                    KartonCollectionView.ScrollTo(
                        0,
                        position: ScrollToPosition.Start,
                        animate: false);
                }
            });
        }
    }
}