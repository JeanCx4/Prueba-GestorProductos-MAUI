using Prueba.ViewModels;

namespace Prueba
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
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
}
