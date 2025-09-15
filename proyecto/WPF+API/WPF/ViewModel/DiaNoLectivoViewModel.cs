using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;
using WPF.DTO.EntityDto.Request;
using WPF.DTO.EntityDto.Response;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class DiaNoLectivoViewModel : ViewModelBase
    {

        private readonly IApiService<DiaNoLectivoResponseDTO> _apiResponseService;
        private readonly IApiService<DiaNoLectivoDTO> _apiCreateService;

        public DiaNoLectivoViewModel(IApiService<DiaNoLectivoResponseDTO> apiResponseService,
            IApiService<DiaNoLectivoDTO> apiCreateService)
        {
            _apiResponseService = apiResponseService;
            _apiCreateService = apiCreateService; 


        }

        [ObservableProperty]
        private DateTime fechaSeleccionada = DateTime.Today;

        [ObservableProperty]
        private ObservableCollection<DiaNoLectivoResponseDTO> diasNoLectivos = new();

        [ObservableProperty]
        private string motivo = string.Empty;

        [ObservableProperty]
        private DiaNoLectivoResponseDTO? diaNoLectivoSeleccionado;

      
        public override async Task LoadAsync()
        {
            var dias = await _apiResponseService.GetAllAsync(Constantes.DiaNoLectivo_URL);
            DiasNoLectivos = new ObservableCollection<DiaNoLectivoResponseDTO>(dias);
        }

        [RelayCommand]
        public async Task MarcarComoNoLectivoAsync()
        {
            if (string.IsNullOrWhiteSpace(Motivo))
                return;

            var dia = new DiaNoLectivoDTO
            {
                Fecha = FechaSeleccionada.Date,
                Motivo = Motivo
            };

            await _apiCreateService.PostAsync(dia, Constantes.DiaNoLectivo_URL);
            Motivo = string.Empty;
            await LoadAsync();
        }

        [RelayCommand]
        private async Task EliminarDiaNoLectivo()
        {
            if (diaNoLectivoSeleccionado == null) return;

            if (MessageBox.Show("¿Deseas eliminar esta dia no Lectivo?", "Confirmar", MessageBoxButton.YesNo)
                != MessageBoxResult.Yes)
                return;

            var eliminado = await _apiResponseService.DeleteAsync(diaNoLectivoSeleccionado.Id, Constantes.HORARIO_URL);

            if (eliminado)
            {
                diasNoLectivos.Remove(diaNoLectivoSeleccionado);
                MessageBox.Show("Dia no lectivo eliminado correctamente.");
            }
            else
            {
                MessageBox.Show("Error al eliminar el dia.");
            }
        }


       

        [RelayCommand]
        private void VolverDash()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel =  mainWindow.DashboardViewModel;
        }
    }
}

