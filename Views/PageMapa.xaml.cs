using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using PM2E1271014.Models;

namespace PM2E1271014.Views;

public partial class PageMapa : ContentPage
{
    private Sitio _sitioActual;

    public PageMapa(Sitio sitio)
    {
        InitializeComponent();
        _sitioActual = sitio;
        Location location = new Location(sitio.Latitud, sitio.Longitud);

        Pin pin = new Pin
        {
            Label = sitio.Descripcion,
            Location = location,
            Type = PinType.Place
        };

        mapaSitio.Pins.Add(pin);

        mapaSitio.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromKilometers(1)));
    }

    private void MostrarUbicacion(double lat, double lon, string descripcion)
    {
        Location location = new Location(lat, lon);

        Pin pin = new Pin
        {
            Label = descripcion, 
            Location = location,
            Type = PinType.Place
        };

        mapaSitio.Pins.Add(pin);
        
        mapaSitio.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromKilometers(1)));
    }

    private async void OnCompartirClicked(object sender, EventArgs e)
    {
        if (_sitioActual != null)
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = "Compartir Ubicación",
                Text = $"Mira este sitio: {_sitioActual.Descripcion}. Ubicación: {_sitioActual.Latitud}, {_sitioActual.Longitud}",
                Uri = $"https://www.google.com/maps/search/?api=1&query={_sitioActual.Latitud},{_sitioActual.Longitud}"
            });
        }
    }
}