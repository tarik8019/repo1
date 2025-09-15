using System.Text.Json.Serialization;
using WPF.DTO.EntityDto.Request;
using WPF.DTO.UserDto;
using WPF.Utils;

namespace WPF.DTO.EntityDto.Response
{
    public class ReservaResponseDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("profesorEmail")]
        public string ProfesorEmail { get; set; }

        [JsonPropertyName("estado")]
        public Estado Estado { get; set; }

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }
        public string FechaReservaFormateada => Fecha.ToString("dd/MM/yyyy");

        [JsonPropertyName("fechaSolicitud")]
        public DateTime FechaSolicitud { get; set; }
        public string FechaSolicitudFormateada => FechaSolicitud.ToString("dd/MM/yyyy");

        [JsonPropertyName("grupo")]
        public string Grupo { get; set; }

        [JsonPropertyName("comentario")]
        public string? Comentario { get; set; }

        [JsonPropertyName("aprobadoPorId")]
        public string? AprobadoPorId { get; set; }

        [JsonPropertyName("aprobadoPor")]
        public UserDTO? AprobadoPor { get; set; }

        [JsonPropertyName("horarioId")]
        public int HorarioId { get; set; }

        [JsonPropertyName("horario")]
        public HorarioDTO Horario { get; set; }
    }
}
