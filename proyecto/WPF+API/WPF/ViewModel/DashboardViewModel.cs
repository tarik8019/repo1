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
        public async Task Horarios()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            var horario = mainWindow.HorarioViewModel;        
            await horario.LoadAsync();
            mainWindow.SelectedViewModel = horario;
        
        }

        [RelayCommand]
        public async Task Reservas()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            var Reserva = mainWindow.ReservaViewModel;
            await Reserva.LoadAsync();
            mainWindow.SelectedViewModel = Reserva;
          
        }

        [RelayCommand]
        public async Task DiaNoLectivo()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            var Dias = mainWindow.DiaNoLectivoViewModel;
            await Dias.LoadAsync();
            mainWindow.SelectedViewModel = Dias;
        }

        [RelayCommand]
        public async Task Login()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.LoginViewModel;
          
        }

        





    }
}
