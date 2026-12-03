using System.Collections.ObjectModel;
using System.Windows.Input;
using Prueba.Data;
using Prueba.Models;
using Prueba.Pages;

namespace Prueba.ViewModels;

public class CategoriasViewModel
{
    private readonly BaseDatos _baseDatos;
    public ObservableCollection<Categoria> Categorias { get; set; }
    public ICommand CargarCategoriasCommand { get; }
    public ICommand CategoriaSeleccionadaCommand { get; }
    public ICommand AbrirFormularioCategoriaCommand { get; }

    public CategoriasViewModel()
    {
        _baseDatos = App.ServiceProvider.GetRequiredService<BaseDatos>();
        Categorias = new ObservableCollection<Categoria>();

        CargarCategoriasCommand = new Command(async () => await CargarCategorias());
        CategoriaSeleccionadaCommand = new Command<Categoria>(async (categoria) => await AbrirProductos(categoria));
        AbrirFormularioCategoriaCommand = new Command(async () => await AbrirFormulario());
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
            await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async Task AbrirProductos(Categoria categoria)
    {
        await Shell.Current.GoToAsync($"productos?categoriaId={categoria.Id}");
        await Application.Current!.MainPage!.Navigation.PushAsync(new ProductosPage(categoria));
    }

    private async Task AbrirFormulario()
    {
        await Application.Current!.MainPage!.DisplayAlert("Info", "Funcionalidad en desarrollo", "OK");
    }
}
