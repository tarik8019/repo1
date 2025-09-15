using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WPF.DTO.EntityDTOs.PedidoDTOs;
using WPF.DTO.EntityDTOs.ProductoDTOs;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class PedidoViewModel : ViewModelBase
    {
        private readonly IApiService<PedidoResponseDTO> _pedidoResponseService;
        private readonly IApiService<PedidoDTO> _pedidoService;
        private readonly IApiService<ProductoResponseDTO> _productoResponseService;
        private readonly IApiService<ProductoDTO> _productoService;
        private readonly IHttpJsonAuthProvider _usuarioService;
        private readonly ILogger<PedidoViewModel> _logger;

        private readonly Dictionary<string, string> _usuarioNombres = new();

        public PedidoViewModel(
            IApiService<PedidoResponseDTO> pedidoResponseService,
            IApiService<PedidoDTO> pedidoService,
            IApiService<ProductoResponseDTO> productoResponseService,
            IApiService<ProductoDTO> productoService,
            IHttpJsonAuthProvider usuarioService,
            ILogger<PedidoViewModel> logger)
        {
            _pedidoResponseService = pedidoResponseService ?? throw new ArgumentNullException(nameof(pedidoResponseService));
            _pedidoService = pedidoService ?? throw new ArgumentNullException(nameof(pedidoService));
            _productoResponseService = productoResponseService ?? throw new ArgumentNullException(nameof(productoResponseService));
            _productoService = productoService ?? throw new ArgumentNullException(nameof(productoService));
            _usuarioService = usuarioService ?? throw new ArgumentNullException(nameof(usuarioService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            Pedidos = new ObservableCollection<PedidoResponseDTO>();
            SelectedPedidoProductos = new ObservableCollection<ProductoResponseDTO>();
            IsBusy = false;
            NuevoProductoNombre = string.Empty;
            NuevoProductoPrecio = 0m;
        }

        [ObservableProperty]
        private ObservableCollection<PedidoResponseDTO> pedidos;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DetalleVisibility))]
        private PedidoResponseDTO? selectedPedido;

        [ObservableProperty]
        private ObservableCollection<ProductoResponseDTO> selectedPedidoProductos;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string nuevoProductoNombre = string.Empty;

        [ObservableProperty]
        private decimal nuevoProductoPrecio;

        public Visibility DetalleVisibility => SelectedPedido != null ? Visibility.Visible : Visibility.Collapsed;

        public Visibility LoadingVisibility => IsBusy ? Visibility.Visible : Visibility.Collapsed;

        public string ObtenerNombreUsuario(PedidoResponseDTO pedido)
        {
            if (pedido == null) return "(n/a)";
            if (_usuarioNombres.TryGetValue(pedido.UsuarioId, out var nombre))
            {
                return nombre;
            }
            return "(cargando...)";
        }

        [RelayCommand]
        private async Task LoadPedidosAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                _usuarioNombres.Clear();
                Pedidos.Clear();

                var pedidosApi = await _pedidoResponseService.GetAllAsync(Constantes.PEDIDO_URL);
                if (pedidosApi == null) return;

                foreach (var pedido in pedidosApi)
                {
                    try
                    {
                        var userDto = await _usuarioService.GetUserByIdAsync(pedido.UsuarioId);
                        _usuarioNombres[pedido.UsuarioId] = userDto?.Nombre ?? "(sin nombre)";
                    }
                    catch (Exception exUser)
                    {
                        _logger.LogWarning(exUser, "No se pudo cargar usuario para Pedido ID {PedidoId}", pedido.Id);
                        _usuarioNombres[pedido.UsuarioId] = "(error usuario)";
                    }
                    Pedidos.Add(pedido);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en LoadPedidosAsync");
                MessageBox.Show($"Error al cargar pedidos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        partial void OnSelectedPedidoChanged(PedidoResponseDTO? oldValue, PedidoResponseDTO? newValue)
        {
            if (newValue != null)
            {
                _ = LoadDetalleProductosAsync(newValue);
            }
            else
            {
                SelectedPedidoProductos.Clear();
            }
        }

        private async Task LoadDetalleProductosAsync(PedidoResponseDTO pedido)
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                SelectedPedidoProductos.Clear();

                if (pedido.Productos == null || pedido.Productos.Count == 0)
                    return;

                // Asignamos directamente, pedido.Productos debe ser ICollection<ProductoResponseDTO>
                SelectedPedidoProductos = new ObservableCollection<ProductoResponseDTO>(pedido.Productos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en LoadDetalleProductosAsync");
                MessageBox.Show($"Error al cargar productos del pedido: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }
        [RelayCommand]
        private async Task AgregarProductoAsync()
        {
            if (!ValidarCampos())
                return;

            IsBusy = true;
            try
            {
                var nuevoProducto = CrearProductoDTO();

                var productoCreado = await CrearProductoEnServidorAsync(nuevoProducto);
                if (productoCreado == null)
                {
                    MostrarMensajeError("Error al crear el producto.");
                    return;
                }

                var pedidoParaActualizar = CrearPedidoConNuevoProducto(productoCreado);

                var pedidoActualizado = await ActualizarPedidoEnServidorAsync(pedidoParaActualizar);
                if (pedidoActualizado == null)
                {
                    MostrarMensajeError("Error al actualizar el pedido con el nuevo producto.");
                    return;
                }

                ActualizarPedidoLocal(pedidoActualizado);
                LimpiarCamposProducto();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar producto");
                MostrarMensajeError($"Error inesperado: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool ValidarCampos()
        {
            if (SelectedPedido == null)
            {
                MostrarMensajeAdvertencia("Seleccione un pedido primero.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(NuevoProductoNombre) || NuevoProductoPrecio <= 0)
            {
                MostrarMensajeAdvertencia("Nombre y precio válido son obligatorios.");
                return false;
            }
            return true;
        }

        private ProductoResponseDTO CrearProductoDTO() => new()
        {
            Nombre = NuevoProductoNombre.Trim(),
            Precio = NuevoProductoPrecio
        };

        private async Task<ProductoResponseDTO?> CrearProductoEnServidorAsync(ProductoResponseDTO producto)
        {
            return await _productoResponseService.PostAsync(producto, Constantes.PRODUCTO_URL);
        }

        private PedidoResponseDTO CrearPedidoConNuevoProducto(ProductoResponseDTO productoCreado)
        {
            var productosExistentes = SelectedPedido.Productos ?? new List<ProductoResponseDTO>();
            return new PedidoResponseDTO
            {
                Id = SelectedPedido.Id,
                Fecha = SelectedPedido.Fecha,
                UsuarioId = SelectedPedido.UsuarioId,
                Productos = new List<ProductoResponseDTO>(productosExistentes) { productoCreado }
            };
        }

        private async Task<PedidoResponseDTO?> ActualizarPedidoEnServidorAsync(PedidoResponseDTO pedido)
        {
            return await _pedidoResponseService.PutAsync(pedido, Constantes.PEDIDO_URL);
        }

        private void ActualizarPedidoLocal(PedidoResponseDTO pedidoActualizado)
        {
            SelectedPedido = pedidoActualizado;

            SelectedPedidoProductos.Clear();
            foreach (var producto in pedidoActualizado.Productos)
                SelectedPedidoProductos.Add(producto);
        }

        private void LimpiarCamposProducto()
        {
            NuevoProductoNombre = string.Empty;
            NuevoProductoPrecio = 0m;
        }

        private void MostrarMensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void MostrarMensajeAdvertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
        }




        [RelayCommand]
        private async Task EliminarProductoAsync(int productoId)
        {
            if (SelectedPedido == null)
            {
                MessageBox.Show("Seleccione un pedido primero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var productoParaEliminar = SelectedPedidoProductos.FirstOrDefault(p => p.Id == productoId);
            if (productoParaEliminar == null)
                return;

            if (MessageBox.Show($"¿Eliminar producto '{productoParaEliminar.Nombre}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            IsBusy = true;
            try
            {
                SelectedPedido.Productos.Remove(productoParaEliminar);

                await _pedidoResponseService.PutAsync(SelectedPedido, Constantes.PEDIDO_URL);

                SelectedPedidoProductos.Remove(productoParaEliminar);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto");
                MessageBox.Show($"Error al eliminar producto: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
            if (mainWindow == null)
            {
                MessageBox.Show("Error al acceder a la ventana principal.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
        }
    }
}
