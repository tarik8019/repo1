using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using WPF.DTO.EntityDTOs.PedidoDTOs;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class PlanetViewViewModel : ViewModelBase
    {
        private readonly IArchivoService<PlanetaCreateDTO> _archivoService;
        private readonly string _apiUrl =Constantes.PLANETA_URL;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GalaxyGridViewViewModel> _logger;

        // Propiedades observables
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string planetType;

        [ObservableProperty]
        private string atmosphere;

        [ObservableProperty]
        private string temperature;

        [ObservableProperty]
        private string imageName;

        [ObservableProperty]
        private string distance;

        // Constructor con solo servicios inyectados
        public PlanetViewViewModel(IArchivoService<PlanetaCreateDTO> archivoService,
             IServiceProvider serviceProvider,
            ILogger<GalaxyGridViewViewModel> logger)
        {
            _archivoService = archivoService;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        // Método para cargar los datos del planeta (DTO)
        public void LoadPlanetData(PlanetaResponseDTO planet)
        {
            if (planet == null) return;

            Name = planet.Name;
            PlanetType = planet.PlanetType;
            Atmosphere = planet.Atmosphere;
            Temperature = planet.Temperature.ToString();
            ImageName = planet.ImageName;
            Distance = planet.Distance.ToString();
        }

        [RelayCommand]
        private async Task ExportarJsonAsync()
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = Constantes.JSON_FILTER,
                FileName = "planetas.json"
            };

            if (saveDialog.ShowDialog() == true)
            {
                await _archivoService.ExportarDesdeApiAsync(_apiUrl, saveDialog.FileName);
            }
        }

        [RelayCommand]
        private async Task ImportarJsonAsync()
        {
            var openDialog = new OpenFileDialog
            {
                Filter = Constantes.JSON_FILTER,
            };

            if (openDialog.ShowDialog() == true)
            {
                await _archivoService.ImportarDesdeArchivoAsync(_apiUrl, openDialog.FileName);
            }
        }

        [RelayCommand]
        private void Volver()
        {
            var mainViewModel = _serviceProvider.GetService<MainViewModel>();
            if (mainViewModel != null)
            {
                mainViewModel.SelectedViewModel = mainViewModel.DashboardViewModel;
                _logger.LogInformation("Cambiado a DashboardViewModel.");
            }
            else
            {
                _logger.LogWarning("No se pudo cambiar a DashboardViewModel. mainViewModel es null.");
            }
        }
    }
}
