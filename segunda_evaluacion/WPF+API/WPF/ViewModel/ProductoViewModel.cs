using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Windows;
using WPF.DTO.EntityDTOs.ProductoDTOs;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class ProductoViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<ProductoResponseDTO> productos;

        [ObservableProperty]
        private bool isBusy;

        private readonly IApiService<ProductoResponseDTO> _iProductoService;
        private readonly ILogger<ProductoViewModel> _logger;

        public ProductoViewModel(
            IApiService<ProductoResponseDTO> iProductoService,
            ILogger<ProductoViewModel> logger)
        {
            _iProductoService = iProductoService ?? throw new ArgumentNullException(nameof(iProductoService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _logger.LogInformation("ListarProductosViewModel creado.");

            Productos = new ObservableCollection<ProductoResponseDTO>();
            _ = LoadProductosAsync(); // carga automática al inicializar
        }

        [RelayCommand]
        private async Task LoadProductosAsync()
        {
            IsBusy = true;
            try
            {
                await Task.Delay(1000);
                var productosList = await _iProductoService.GetAllAsync(Constantes.PRODUCTO_URL);
                Productos.Clear();

                if (productosList != null)
                {
                    foreach (var producto in productosList)
                    {
                        Productos.Add(producto);
                    }
                    _logger.LogInformation("Productos cargados correctamente.");
                }
                else
                {
                    _logger?.LogWarning("La lista de productos vino nula.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los productos.");
                MessageBox.Show($"Ocurrió un error al cargar los productos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void VolverDash()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            if (mainWindow != null)
            {
                mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
                _logger.LogInformation("Cambiado a DashboardViewModel.");
            }
            else
            {
                _logger.LogWarning("No se pudo cambiar a DashboardViewModel. mainWindow es null.");
            }
        }
    }
}