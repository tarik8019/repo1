using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
namespace WPF.ViewModel
{
    public partial class DashboardViewModel : ViewModelBase
    {
        public DashboardViewModel()
        {
                   
        }

        [RelayCommand]
        public async Task Productos()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.ProductoViewModel;
            await LoadAsync();
        }

        [RelayCommand]
        public async Task Pedidos()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.PedidoViewModel;
            await LoadAsync();
        }



        [RelayCommand]
        public async Task Login()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.LoginViewModel;
          
        }


        [RelayCommand]
        public async Task Register()
        {

            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.RegisterViewModel;
        }


        [RelayCommand]
        public async Task ImportarExportar()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.ImportarExportarViewModel;
            await LoadAsync();
        }

    }
}
