using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;
using WPF.DTO.EntityDto.Response;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.ViewModel
{
    public partial class ReservaViewModel : ViewModelBase
    {

      private readonly IApiService<ReservaResponseDTO> _iApiService;
        private readonly IEmailProvider _emailProvider;
        public ReservaViewModel(IApiService<ReservaResponseDTO> iApiService, IEmailProvider emailProvider)
        {
            _iApiService = iApiService;
            _emailProvider = emailProvider;

        }

        [ObservableProperty]
        private ObservableCollection<ReservaResponseDTO> reservasPendientes = new();


        public override async Task LoadAsync()
        {
            try
            {
                var reservas = await _iApiService.GetAllAsync(Constantes.RESERVA_URL);

                if (reservas == null)
                {
                    MessageBox.Show("La lista de reservas es null.");
                }
                else if (!reservas.Any())
                {
                    MessageBox.Show("La lista de reservas está vacía.");
                }
                else
                {
                    ReservasPendientes = new ObservableCollection<ReservaResponseDTO>(reservas);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando reservas: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task ActualizarReservasAsync()
        {
            try
            {
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error actualizando reservas: {ex.Message}");
            }
        }

            [RelayCommand]
        public async Task AprobarReservaAsync(object? parameter)
        {
            if (parameter is not ReservaResponseDTO reserva)
            {
                MessageBox.Show("El parámetro no es válido.");
                return;
            }
            var aprobadoPor = reserva.AprobadoPor;
            var horario = reserva.Horario;


            reserva.Estado = Estado.Aprobada;
            await _iApiService.PutAsync(reserva, Constantes.RESERVA_URL);
            NotificarProfesor(reserva.ProfesorEmail, Constantes.RESERVA_APROBADA);
            MessageBox.Show($"Reserva con ID {reserva.Id} ha sido aprobada correctamente.", "Aprobación Exitosa");

            await LoadAsync();
        }

        [RelayCommand]
        public async Task RechazarReservaAsync(object? parameter)
        {
            if (parameter is not ReservaResponseDTO reserva)
            {
                MessageBox.Show("El parámetro no es válido.");
                return;
            }

            //reserva.Estado = Estado.Rechazada;
            //await _iApiService.PutAsync(reserva, Constantes.RESERVA_URL);
            await _iApiService.DeleteAsync(reserva.Id, Constantes.RESERVA_URL);
            NotificarProfesor(reserva.ProfesorEmail, Constantes.RESERVA_RECHAZADA);
            MessageBox.Show($"Rechazando reserva con ID: {reserva.Id}");
            await LoadAsync();
        }

        private async void NotificarProfesor(string emailDestino, string cuerpo)
        {
          

            string asunto = "Solicitud de reserva recibida";
            

            try
            {
                await _emailProvider.EnviarCorreoAsync(emailDestino, asunto, cuerpo);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("No se pudo enviar el correo: " + ex.Message);
            }
        }

        [RelayCommand]
        private void VolverDash()
        {
            var mainWindow = App.Current.Services.GetService<MainViewModel>();
            mainWindow.SelectedViewModel = mainWindow.DashboardViewModel;
        }
    }
}
