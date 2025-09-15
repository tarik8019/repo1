using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WPF.Interfaces;
using WPF.Utils;
using System.Collections.ObjectModel;
using WPF.DTO.EntityDTOs.PedidoDTOs;
using System.Windows;

namespace WPF.ViewModel
{
    public partial class AddPlanetViewModel : ViewModelBase
    {
        private readonly IApiService<PlanetaCreateDTO> _planetService;

      
        public AddPlanetViewModel(IApiService<PlanetaCreateDTO> planetService)
        {
            _planetService = planetService;

            PlanetNames = new ObservableCollection<string>
            {
                "Not_found.png",
                "Planet_1.jpg",
                "Planet_2.jpg",
                "Planet_3.jpg",
                "Planet_4.jpg",
                "Planet_5.jpg",
                "Planet_6.jpg",
                "Planet_7.jpg",
                "Planet_8.jpg",
                "Planet_9.jpg",
                "Planet_10.jpg",
                "Planet_11.jpg"
            };
        }

        [ObservableProperty] private string name = "";
        [ObservableProperty] private string distance = "";
        [ObservableProperty] private string planetType = "";
        [ObservableProperty] private string atmosphere = "";
        [ObservableProperty] private string temperature = "";

        // Esta propiedad reemplaza al TextBox original
        [ObservableProperty] private string selectedPlanetName = "";

        public ObservableCollection<string> PlanetNames { get; }

        public Action? CloseAction { get; set; }

        public Action<string>? NotifyUser;

        [RelayCommand]
        private async Task SaveAsync()
        {
          
            if (!int.TryParse(distance, out int parsedDistance))
            {
                MessageBox.Show("Distancia no es un número válido.");
                return;
            }

            if (!int.TryParse(temperature, out int parsedTemperature))
            {
                MessageBox.Show("Temperatura no es un número válido.");
                return;
            }
            var newPlanet = new PlanetaCreateDTO(
                   name,
                  parsedDistance,
                   planetType,
                   atmosphere,
                   parsedTemperature,    
                   selectedPlanetName
                   

                );
           

            try
            {
                var result = await _planetService.PostAsync(newPlanet, $"{Constantes.PLANETA_URL}");
         
                if (result != null)
                {
                    MessageBox.Show("Planeta guardado correctamente.");
                  
                }
                else
                {
                    MessageBox.Show( "Error: No se pudo guardar el planeta.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            CloseAction?.Invoke();
        }
    }
}
