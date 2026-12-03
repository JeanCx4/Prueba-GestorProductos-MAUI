using System.Collections.ObjectModel;
using System.Windows.Input;
using Prueba.Data;
using Prueba.Models;

namespace Prueba.ViewModels;

public class ProductosViewModel
{
    private readonly BaseDatos _baseDatos;
    private readonly Categoria _categoria;

    public ObservableCollection<Producto> Productos { get; set; }
    public string CategoriaNombre { get; set; }
    public ICommand CargarProductosCommand { get; }

    public ProductosViewModel(Categoria categoria)
    {
        _baseDatos = App.ServiceProvider.GetRequiredService<BaseDatos>();
        _categoria = categoria;
        CategoriaNombre = categoria.Nombre ?? "Productos";
        Productos = new ObservableCollection<Producto>();
        CargarProductosCommand = new Command(async () => await CargarProductos());
    }

    private async Task CargarProductos()
    {
        try
        {
            var productos = await _baseDatos.ObtenerProductosPorCategoria(_categoria.Id);
            Productos.Clear();
            foreach (var producto in productos)
            {
                Productos.Add(producto);
            }
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Error", $"Error al cargar productos: {ex.Message}", "OK");
        }
    }
}
