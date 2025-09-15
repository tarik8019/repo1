using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using WPF.DTO.EntityDTOs.PedidoDTOs;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class GalaxyGridViewViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<PlanetaResponseDTO> planets = new();

        [ObservableProperty]
        private bool isBusy;

        private readonly IApiService<PlanetaResponseDTO> _planetService;
        private readonly IArchivoService<PlanetaCreateDTO> _archivoService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GalaxyGridViewViewModel> _logger;

        public GalaxyGridViewViewModel(
            IApiService<PlanetaResponseDTO> planetService,
            IArchivoService<PlanetaCreateDTO> archivoService,
            IServiceProvider serviceProvider,
            ILogger<GalaxyGridViewViewModel> logger)
        {
            _planetService = planetService;
            _archivoService = archivoService;
            _serviceProvider = serviceProvider;
            _logger = logger;

            _logger.LogInformation("GalaxyGridViewModel creado.");
            _ = LoadPlanetsAsync();
        }

        [RelayCommand]
        private async Task LoadPlanetsAsync()
        {
            IsBusy = true;
            try
            {
                await Task.Delay(1000); // Simula carga
                var result = await _planetService.GetAllAsync(Constantes.PLANETA_URL);
                Planets.Clear();
                if (result != null)
                {
                    foreach (var planet in result)
                        Planets.Add(planet);
                    _logger.LogInformation("Planetas cargados correctamente.");
                }
                else
                {
                    _logger.LogWarning("La lista de planetas vino vacía o nula.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los planetas.");
                MessageBox.Show($"Ocurrió un error al cargar los planetas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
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
