using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.HorarioDTO
{
    public class CreateHorarioDTO
    {
        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [Required]
        public string DiaSemana { get; set; }

        public string? Descripcion { get; set; }
    }

}
