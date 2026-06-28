using PM2E1271014.Models;
using PM2E1271014.Services;

namespace PM2E1271014.Views;

public partial class PageAddSitio : ContentPage
{
    private string _fotoBase64;
    private readonly DatabaseServices _dbService = new();

    public PageAddSitio()
    {
        InitializeComponent();
    }

    private async void btnTomarFoto_Clicked(object sender, EventArgs e)
    {
        try
        {
            var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (cameraStatus != PermissionStatus.Granted)
            {
                cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
                if (cameraStatus != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permiso", "Necesitamos acceso a la cámara.", "OK");
                    return;
                }
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo != null)
            {
                using var stream = await photo.OpenReadAsync();
                var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();

                _fotoBase64 = Convert.ToBase64String(imageBytes);
                imgSitio.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error de Cámara", $"No se pudo tomar la foto: {ex.Message}", "OK");
        }
    }
    private async void btnObtenerUbicacion_Clicked(object sender, EventArgs e)
    {
        var statusLoc = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (statusLoc != PermissionStatus.Granted)
        {
            statusLoc = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }

        if (statusLoc == PermissionStatus.Granted)
        {
            try
            {
                var location = await Geolocation.Default.GetLocationAsync();
                if (location != null)
                {
                    txtLatitud.Text = location.Latitude.ToString();
                    txtLongitud.Text = location.Longitude.ToString();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "No se pudo obtener la ubicación: " + ex.Message, "OK");
            }
        }
        else
        {
            await DisplayAlert("Permiso Denegado", "No se puede acceder al GPS sin permiso", "OK");
        }
    }
    private async void btnGuardar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtDescripcion.Text) || string.IsNullOrEmpty(_fotoBase64))
        {
            await DisplayAlert("Error", "Faltan campos por completar o foto", "OK");
            return;
        }

        var nuevoSitio = new Sitio
        {
            Descripcion = txtDescripcion.Text,
            Latitud = double.TryParse(txtLatitud.Text, out double lat) ? lat : 0.0,
            Longitud = double.TryParse(txtLongitud.Text, out double lon) ? lon : 0.0,
            FotoBase64 = _fotoBase64
        };

        await _dbService.InsertSitio(nuevoSitio);
        await DisplayAlert("Éxito", "Sitio guardado correctamente", "OK");

        txtDescripcion.Text = string.Empty;
        txtLatitud.Text = string.Empty;
        txtLongitud.Text = string.Empty;
        imgSitio.Source = null;
        _fotoBase64 = null;
    }
}