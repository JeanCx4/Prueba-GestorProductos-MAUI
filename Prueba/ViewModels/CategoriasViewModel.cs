using System.Collections.ObjectModel;
using System.Windows.Input;
using Prueba.Data;
using Prueba.Models;

namespace Prueba.ViewModels;

public class CategoriasViewModel
{
    private readonly BaseDatos _baseDatos;
    public ObservableCollection<Categoria> Categorias { get; set; }
    public ICommand CargarCategoriasCommand { get; }

    public CategoriasViewModel()
    {
        _baseDatos = App.ServiceProvider.GetRequiredService<BaseDatos>();
        Categorias = new ObservableCollection<Categoria>();
        CargarCategoriasCommand = new Command(async () => await CargarCategorias());
    }

    private async Task CargarCategorias()
    {
        try
        {
            var categorias = await _baseDatos.ObtenerCategorias();
            Categorias.Clear();
            foreach (var categoria in categorias)
            {
                Categorias.Add(categoria);
            }
        }
        catch (Exception ex)
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is not null)
            {
                await page.DisplayAlertAsync("Error", $"Error al cargar categorías: {ex.Message}", "OK");
            }
        }
    }
}