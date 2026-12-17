using System.ComponentModel;
using Microsoft.Maui.Graphics;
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

        RaspodjelaGrafikon.Drawable =
            new RaspodjelaDrawable(_vm);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _vm.PropertyChanged -= Vm_PropertyChanged;
        _vm.PropertyChanged += Vm_PropertyChanged;

        await _vm.UcitajStatistiku();

        RaspodjelaGrafikon.Invalidate();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _vm.PropertyChanged -= Vm_PropertyChanged;
    }

    private async void Nazad_Clicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void Vm_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(_vm.DanasnjiTermini) ||
            e.PropertyName == nameof(_vm.DanasnjiZavrseni) ||
            e.PropertyName == nameof(_vm.DanasnjiSlobodni) ||
            e.PropertyName == nameof(_vm.PrikaziDanas))
        {
            RaspodjelaGrafikon.Invalidate();
        }
    }

    // ==========================================
    // KRUZNI GRAFIKON
    // ==========================================

    private sealed class RaspodjelaDrawable : IDrawable
    {
        private readonly StatistikaViewModel _vm;

        public RaspodjelaDrawable(StatistikaViewModel vm)
        {
            _vm = vm;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float cx = dirtyRect.Center.X;
            float cy = dirtyRect.Center.Y;

            float radius =
                Math.Min(dirtyRect.Width, dirtyRect.Height)
                / 2 - 22;

            if (radius <= 0)
                return;

            float debljina = 20;

            // Pozadina grafikona

            canvas.StrokeSize = debljina;
            canvas.StrokeColor = Color.FromArgb("#E2EAED");

            canvas.DrawCircle(cx, cy, radius);

            int ukupno = _vm.DanasnjiTermini;

            if (ukupno > 0)
            {
                float ugao = 0;

                // Zavrseni termini

                IscrtajSegment(
                    canvas,
                    cx,
                    cy,
                    radius,
                    ref ugao,
                    _vm.DanasnjiZavrseni,
                    ukupno,
                    Color.FromArgb("#388E3C"));

                // Slobodni termini

                IscrtajSegment(
                    canvas,
                    cx,
                    cy,
                    radius,
                    ref ugao,
                    _vm.DanasnjiSlobodni,
                    ukupno,
                    Color.FromArgb("#D9A441"));

                // Ostali termini

                IscrtajSegment(
                    canvas,
                    cx,
                    cy,
                    radius,
                    ref ugao,
                    _vm.DanasnjiOstali,
                    ukupno,
                    Color.FromArgb("#087F8C"));
            }

            // Broj u sredini

            canvas.FontColor = Color.FromArgb("#183E4C");
            canvas.FontSize = 34;
            canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;

            canvas.DrawString(
                ukupno.ToString(),
                cx - radius,
                cy - 32,
                radius * 2,
                42,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);

            // Opis ispod broja

            canvas.FontSize = 12;
            canvas.FontColor = Color.FromArgb("#647D89");
            canvas.Font = Microsoft.Maui.Graphics.Font.Default;

            canvas.DrawString(
                "Ukupno termina",
                cx - radius,
                cy + 10,
                radius * 2,
                24,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);
        }

        private static void IscrtajSegment(
            ICanvas canvas,
            float cx,
            float cy,
            float radius,
            ref float ugao,
            int vrijednost,
            int ukupno,
            Color boja)
        {
            if (vrijednost <= 0 || ukupno <= 0)
                return;

            float raspon =
                (float)vrijednost / ukupno * 360;

            canvas.StrokeColor = boja;

            if (raspon >= 359.99f)
            {
                canvas.DrawCircle(cx, cy, radius);
                ugao += raspon;
                return;
            }

            // Iscrtavanje segmenta pomocu putanje

            var putanja = new PathF();

            int koraci = Math.Max(
                2,
                (int)Math.Ceiling(raspon / 2));

            for (int i = 0; i <= koraci; i++)
            {
                double trenutniUgao =
                    (ugao + raspon * i / koraci - 90)
                    * Math.PI / 180;

                float x = cx +
                    radius * (float)Math.Cos(trenutniUgao);

                float y = cy +
                    radius * (float)Math.Sin(trenutniUgao);

                if (i == 0)
                    putanja.MoveTo(x, y);
                else
                    putanja.LineTo(x, y);
            }

            canvas.DrawPath(putanja);

            ugao += raspon;
        }
    }
}