using Prueba.ViewModels;

namespace Prueba.Pages;

public partial class CategoriasPage : ContentPage
{
    public CategoriasPage()
    {
        InitializeComponent();
        BindingContext = new CategoriasViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((CategoriasViewModel)BindingContext).CargarCategoriasCommand.Execute(null);
    }
}
