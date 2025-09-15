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
        public async Task GalaxyOverView()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.GalaxyOverViewModel;
            await LoadAsync();
        }

        [RelayCommand]
        public async Task GalaxyGridView()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.GalaxyGridViewViewModel;
            await LoadAsync();
        }


        [RelayCommand]
        public async Task ImportarExportar()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.PlanetViewViewModel;
            await LoadAsync();
        }

      

    }
}
