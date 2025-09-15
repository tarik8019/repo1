using ApiRest.Models.DTOs.ReservaDTO;
using System.Text.Json.Serialization;

namespace ApiRest.Models.DTOs.HorarioDTO
{
    public class HorarioResponseDTO
    {
        public int Id { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFin { get; set; }

        public string DiaSemana { get; set; }

        public string? Descripcion { get; set; }

        [JsonIgnore]
        public ICollection<ReservaResponseDTO> Reservas { get; set; } = new List<ReservaResponseDTO>();
    }

}
