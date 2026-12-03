using Prueba.Data;
using Prueba.Models;

namespace Prueba.Pages;

public partial class DetallesPage : ContentPage
{
    private readonly Categoria _categoria;
    private readonly BaseDatos _bd;

    public DetallesPage(Categoria categoria)
    {
        InitializeComponent();
        _categoria = categoria;
        _bd = App.ServiceProvider.GetRequiredService<BaseDatos>();

        TituloLabel.Text = _categoria.Nombre ?? "Productos";
        this.Title = _categoria.Nombre ?? "Detalles";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        VolverButton.Clicked += OnVolverClicked;
        await CargarProductosAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        VolverButton.Clicked -= OnVolverClicked;
    }

    private async Task CargarProductosAsync()
    {
        try
        {
            var productos = await _bd.ObtenerProductosPorCategoria(_categoria.Id);
            productosCollectionView.ItemsSource = productos;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnAgregarProductoClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreProductoEntry.Text))
        {
            await DisplayAlertAsync("Aviso", "Ingresa el nombre del producto.", "OK");
            return;
        }

        decimal.TryParse(PrecioEntry.Text, out decimal precio);
        int.TryParse(StockEntry.Text, out int stock);

        var nuevoProducto = new Producto
        {
            CategoriaId = _categoria.Id,
            Nombre = NombreProductoEntry.Text.Trim(),
            Descripcion = DescripcionProductoEntry.Text?.Trim() ?? string.Empty,
            Precio = precio,
            Stock = stock,
            FechaCreacion = DateTime.Now
        };

        await _bd.GuardarProducto(nuevoProducto);

        NombreProductoEntry.Text = string.Empty;
        DescripcionProductoEntry.Text = string.Empty;
        PrecioEntry.Text = string.Empty;
        StockEntry.Text = string.Empty;

        await CargarProductosAsync();
    }

    private async void OnEliminarProductoClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: Producto producto })
            return;

        await _bd.EliminarProducto(producto.Id);
        await CargarProductosAsync();
    }

    private async void OnVolverClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}