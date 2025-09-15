using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Windows;
using WPF.DTO.EntityDTOs.PedidoDTOs;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class GalaxyOverViewModel : ViewModelBase
    {
        private readonly IApiService<PlanetaResponseDTO> _planetService;
        private readonly IArchivoService<PlanetaCreateDTO> _archivoService;
        private readonly IServiceProvider _serviceProvider;

        public ObservableCollection<PlanetaResponseDTO> Planets { get; } = new();

      


        [ObservableProperty]
        private PlanetViewViewModel? selectedPlanetViewModel;

        public GalaxyOverViewModel(
            IApiService<PlanetaResponseDTO> planetService,
            IArchivoService<PlanetaCreateDTO> archivoService,
            IServiceProvider serviceProvider)
        {
            _planetService = planetService;
            _archivoService = archivoService;
            _serviceProvider = serviceProvider;

            _ = LoadPlanetsAsync();
        }

        [RelayCommand]
        private async Task LoadPlanetsAsync()
        {
            var planets = await _planetService.GetAllAsync($"{Constantes.PLANETA_URL}");

            Planets.Clear();
            foreach (var p in planets)
            {
                Planets.Add(p);
            }
        }

        [RelayCommand]
        private void AddPlanet()
        {
            var mainViewModel = _serviceProvider.GetService<MainViewModel>();
            if (mainViewModel != null)
            {
                mainViewModel.SelectedViewModel = mainViewModel.AddPlanetViewModel;
            }
            else
            {
                MessageBox.Show("No se pudo acceder a MainViewModel", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void SelectPlanet(PlanetaResponseDTO planet)
        {
            if (planet == null) return;

            // Creamos el ViewModel inyectando el servicio
            var planetVM = new PlanetViewViewModel(_archivoService, _serviceProvider, _serviceProvider.GetRequiredService<ILogger<GalaxyGridViewViewModel>>());


            // Cargamos los datos del planeta seleccionado
            planetVM.LoadPlanetData(planet);

            SelectedPlanetViewModel = planetVM;
        }

    }
}
