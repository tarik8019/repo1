using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;


namespace WPF.ViewModel
{
    public partial class DashboardViewModel : ViewModelBase
    {

       
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(JuegoCommand))]
        bool isLoggedIn;

        public DashboardViewModel()
        {
                   
        }

        [RelayCommand(CanExecute = nameof(CanIniciarJuego))]
        public async Task Juego()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.JuegoViewModel;
            await LoadAsync();
        }
        public bool CanIniciarJuego() => IsLoggedIn;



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
