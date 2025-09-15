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
    public partial class HorarioViewModel : ViewModelBase
    {
        private readonly IApiService<HorarioResponseDTO> _horarioResponseService;
        private readonly IApiService<HorarioDTO> _horarioCreateService;

        public HorarioViewModel(
            IApiService<HorarioResponseDTO> horarioResponseService,
            IApiService<HorarioDTO> horarioCreateService)
        {
            _horarioResponseService = horarioResponseService;
            _horarioCreateService = horarioCreateService;
         
        }

        public List<string> DiasSemana { get; } = new()
        {
            "Lunes", "Martes", "Miércoles", "Jueves", "Viernes"
        };

        public List<string> Descripcion { get; } = new()
        {
            "1ª hora", "2ª hora", "3ª hora", "4ª hora", "5ª hora",
            "6ª hora", "7ª hora", "8ª hora", "9ª hora", "10ª hora",
            "11ª hora", "12ª hora", "Recreo", "Jornada partida"
        };

        [ObservableProperty]
        private ObservableCollection<HorarioResponseDTO> horarios = new();

        [ObservableProperty]
        private HorarioResponseDTO? horarioSeleccionado;

        [ObservableProperty]
        private string nuevoDiaSemana = "Lunes";

        [ObservableProperty]
        private DateTime? nuevaHoraInicio;

        [ObservableProperty]
        private DateTime? nuevaHoraFin;


        [ObservableProperty]
        private string nuevaDescripcion = string.Empty;

        public TimeSpan? NuevaHoraInicioSpan => NuevaHoraInicio.HasValue
     ? new TimeSpan(NuevaHoraInicio.Value.Hour, NuevaHoraInicio.Value.Minute, 0)
     : null;

        public TimeSpan? NuevaHoraFinSpan => NuevaHoraFin.HasValue
            ? new TimeSpan(NuevaHoraFin.Value.Hour, NuevaHoraFin.Value.Minute, 0)
            : null;

        public override async Task LoadAsync()
        {
            try
            {
                var lista = await _horarioResponseService.GetAllAsync(Constantes.HORARIO_URL);
                Horarios = new ObservableCollection<HorarioResponseDTO>(lista);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los horarios: {ex.Message}");
            }
        }

        private bool EsRecreo(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion)) return false;

            string descLower = descripcion.ToLower();

          
            return descLower.Contains("recreo") || descLower.Contains("jornada partida") || descLower.Contains("descanso");
        }



        [RelayCommand]
        private async Task AgregarHorario()
        {

            if (NuevaHoraFinSpan == null || NuevaHoraInicioSpan == null)
            {
                MessageBox.Show("Debes seleccionar hora de inicio y hora fin.");
                return;
            }

            if (NuevaHoraFinSpan <= NuevaHoraInicioSpan)
            {
                MessageBox.Show("La hora de fin debe ser posterior a la de inicio.");
                return;
            }


            bool esRecreo = EsRecreo(NuevaDescripcion);
            var franjasDia = Horarios.Where(h => h.DiaSemana == NuevoDiaSemana).ToList();
            var recreos = franjasDia.Where(h => EsRecreo(h.Descripcion)).ToList();

            if (SeSolapaCon(franjasDia))
            {
                MessageBox.Show(esRecreo
                    ? "El recreo se solapa con una clase existente."
                    : "La franja se solapa con otra clase.");
                return;
            }

            if (!esRecreo && !TieneMargenExactoEntreClases(franjasDia)) 
            {
                MessageBox.Show("La franja no respeta los 5 minutos de margen con otra clase.");
                return;
            }


            if (SeSolapaCon(recreos))
            {
                MessageBox.Show("La franja se solapa con un recreo existente.");
                return;
            }

            var nuevoHorario = new HorarioDTO
            {
                DiaSemana = NuevoDiaSemana,
                HoraInicio = NuevaHoraInicioSpan,
                HoraFin = NuevaHoraFinSpan,
                Descripcion = NuevaDescripcion
            };

            var resultado = await _horarioCreateService.PostAsync(nuevoHorario, Constantes.HORARIO_URL);

            if (resultado != null)
            {
                Horarios.Add(new HorarioResponseDTO
                {
                    Id = resultado.Id,
                    DiaSemana = resultado.DiaSemana,
                    HoraInicio = resultado.HoraInicio,
                    HoraFin = resultado.HoraFin,
                    Descripcion = resultado.Descripcion,
                    Reservas = new List<ReservaResponseDTO>()
                });

                MessageBox.Show("Horario agregado correctamente.");
            }
            else
            {
                MessageBox.Show("Error al agregar la franja.");
            }
        }

        private bool SeSolapaCon(IEnumerable<HorarioResponseDTO> horarios)
        {
            return horarios.Any(h =>
            {
                if (h.HoraInicio == null || h.HoraFin == null || NuevaHoraInicioSpan == null || NuevaHoraFinSpan == null)
                    return false;

                var inicio = h.HoraInicio.Value;
                var fin = h.HoraFin.Value;

                return NuevaHoraInicioSpan.Value < fin && NuevaHoraFinSpan.Value > inicio;
            });

        }


        private bool TieneMargenExactoEntreClases(IEnumerable<HorarioResponseDTO> clasesExistentes)
        {
            if (NuevaHoraInicioSpan == null || NuevaHoraFinSpan == null)
                return false;

            TimeSpan margen = TimeSpan.FromMinutes(5);
            var clasesOrdenadas = clasesExistentes.OrderBy(c => c.HoraInicio).ToList();

            var claseAnterior = clasesOrdenadas
                .Where(c => c.HoraFin <= NuevaHoraInicioSpan.Value)
                .OrderByDescending(c => c.HoraFin)
                .FirstOrDefault();

            var claseSiguiente = clasesOrdenadas
                .Where(c => c.HoraInicio >= NuevaHoraFinSpan.Value)
                .OrderBy(c => c.HoraInicio)
                .FirstOrDefault();

            bool esRecreoNuevo = EsRecreo(NuevaDescripcion);

            
            if (claseAnterior != null)
            {
                bool esRecreoAnterior = EsRecreo(claseAnterior.Descripcion);

                if (esRecreoAnterior || esRecreoNuevo)
                {
                  
                    if (NuevaHoraInicioSpan.Value != claseAnterior.HoraFin)
                        return false;
                }
                else
                {
                   
                    if ((NuevaHoraInicioSpan.Value - claseAnterior.HoraFin) != margen)
                        return false;
                }
            }
            else
            {
                
            }

     
            if (claseSiguiente != null)
            {
                bool esRecreoSiguiente = EsRecreo(claseSiguiente.Descripcion);

                if (esRecreoSiguiente || esRecreoNuevo)
                {
                  
                    if (NuevaHoraFinSpan.Value != claseSiguiente.HoraInicio)
                        return false;
                }
                else
                {
                    
                    if ((claseSiguiente.HoraInicio - NuevaHoraFinSpan.Value) != margen)
                        return false;
                }
            }
            else
            {
               
            }

            return true;
        }






        [RelayCommand]
        private async Task EliminarHorario()
        {
            if (HorarioSeleccionado == null) return;

            if (MessageBox.Show("¿Deseas eliminar esta franja?", "Confirmar", MessageBoxButton.YesNo)
                != MessageBoxResult.Yes)
                return;

            var eliminado = await _horarioResponseService.DeleteAsync(HorarioSeleccionado.Id, Constantes.HORARIO_URL);

            if (eliminado)
            {
                Horarios.Remove(HorarioSeleccionado);
                MessageBox.Show("Horario eliminado correctamente.");
            }
            else
            {
                MessageBox.Show("Error al eliminar la franja.");
            }
        }

        [RelayCommand]
        private async Task GuardarCambiosAsync()
        {
            if (!Horarios.Any())
            {
                MessageBox.Show("No hay franjas para guardar.");
                return;
            }

            var errores = ValidarHorarios();

            if (errores.Any())
            {
                MessageBox.Show("Corrige los siguientes errores:\n" + string.Join("\n", errores));
                return;
            }

            try
            {
                foreach (var horario in Horarios)
                {
                    await _horarioResponseService.PutAsync(horario, Constantes.HORARIO_URL);
                }

                await LoadAsync();
                MessageBox.Show("Cambios guardados correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error guardando cambios: {ex.Message}");
            }
        }

        private List<string> ValidarHorarios()
        {
            var errores = new List<string>();

            foreach (var grupo in Horarios.GroupBy(h => h.DiaSemana))
            {
                var franjas = grupo.OrderBy(h => h.HoraInicio).ToList();

                for (int i = 0; i < franjas.Count - 1; i++)
                {
                    var actual = franjas[i];
                    var siguiente = franjas[i + 1];

                    if (actual.HoraFin > siguiente.HoraInicio)
                    {
                        errores.Add($"[{grupo.Key}] Solapamiento entre {actual.HoraInicio:hh\\:mm} y {siguiente.HoraInicio:hh\\:mm}");
                    }
                }
            }

            return errores;
        }

        [RelayCommand]
        private void VolverDash()
        {
            var main = App.Current.Services.GetService<MainViewModel>();
            if (main != null)
            {
                main.SelectedViewModel = main.DashboardViewModel;
            }
        }
    }
}
