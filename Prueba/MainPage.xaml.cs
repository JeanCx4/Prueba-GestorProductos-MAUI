using Prueba.Data;
using Prueba.Models;
using Prueba.Pages;

namespace Prueba;

public partial class MainPage : ContentPage
{
    private readonly BaseDatos _baseDatos;

    public MainPage()
    {
        InitializeComponent();
        _baseDatos = App.ServiceProvider.GetRequiredService<BaseDatos>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarCategoriasAsync();
    }

    private async Task CargarCategoriasAsync()
    {
        try
        {
            var categorias = await _baseDatos.ObtenerCategorias();
            categoriasCollectionView.ItemsSource = categorias;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Error al cargar categorías: {ex.Message}", "OK");
        }
    }

    private async void OnAgregarCategoriaClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreCategoriaEntry.Text))
        {
            await DisplayAlertAsync("Aviso", "Ingresa un nombre para la categoría.", "OK");
            return;
        }

        var nueva = new Categoria
        {
            Nombre = NombreCategoriaEntry.Text.Trim(),
            Descripcion = DescripcionCategoriaEntry.Text?.Trim() ?? string.Empty,
            FechaCreacion = DateTime.Now
        };

        await _baseDatos.GuardarCategoria(nueva);
        NombreCategoriaEntry.Text = string.Empty;
        DescripcionCategoriaEntry.Text = string.Empty;

        await CargarCategoriasAsync();
    }

    private async void OnEliminarCategoriaClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: Categoria categoria })
            return;

        bool confirmar = await DisplayAlertAsync(
            "Confirmar",
            $"¿Eliminar '{categoria.Nombre}' y sus productos?",
            "Sí",
            "No");

        if (!confirmar)
            return;

        await _baseDatos.EliminarCategoria(categoria.Id);
        await CargarCategoriasAsync();
    }

    private async void OnCategoriaSeleccionada(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Categoria categoria)
            return;

        categoriasCollectionView.SelectedItem = null;

        try
        {
            await Navigation.PushAsync(new DetallesPage(categoria));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"Error al abrir productos: {ex.Message}", "OK");
        }
    }
}