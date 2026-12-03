using Prueba.ViewModels;
using Prueba.Models;

namespace Prueba.Pages;

public partial class ProductosPage : ContentPage
{
    public ProductosPage(Categoria categoria)
    {
        InitializeComponent();
        BindingContext = new ProductosViewModel(categoria);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((ProductosViewModel)BindingContext).CargarProductosCommand.Execute(null);
    }
}
