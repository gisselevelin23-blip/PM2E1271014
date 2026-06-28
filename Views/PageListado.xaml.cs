using PM2E1271014.Services;
using PM2E1271014.Models;
using System.Collections.ObjectModel;
using System.Linq; 

namespace PM2E1271014.Views;

public partial class PageListado : ContentPage
{
    DatabaseServices _dbService = new DatabaseServices();

    public PageListado()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listaSitios.ItemsSource = await _dbService.GetSitios();
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var sitio = e.CurrentSelection.FirstOrDefault() as Sitio;
        if (sitio == null) return;

        bool respuesta = await DisplayAlert("Acción", "¿Desea ir a la ubicación indicada?", "Yes", "No");

        if (respuesta)
        {
            await Navigation.PushAsync(new PageMapa(sitio));
        }

        listaSitios.SelectedItem = null;
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var sitio = (Sitio)button.CommandParameter;

        if (await DisplayAlert("Confirmar", "¿Eliminar este sitio?", "Sí", "No"))
        {
            await _dbService.DeleteSitio(sitio); 
            listaSitios.ItemsSource = await _dbService.GetSitios();
        }
    }
}