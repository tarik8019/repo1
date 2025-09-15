using WPF.DTO.UserDto;
using System.Text.Json.Serialization;
using WPF.Utils;


namespace WPF.DTO.EntityDto.Request
{
    public class ReservaDTO
    {

        [JsonPropertyName("profesorEmail")]
        public string ProfesorEmail { get; set; } 
        [JsonPropertyName("estado")]
        public Estado Estado { get; set; } 

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("fechaSolicitud")]
        public DateTime FechaSolicitud { get; set; }

        [JsonPropertyName("grupo")]
        public string Grupo { get; set; }

        [JsonPropertyName("comentario")]
        public string? Comentario { get; set; }

        [JsonPropertyName("aprobadoPorId")]
        public string? AprobadoPorId { get; set; }

        [JsonPropertyName("aprobadoPor")]
        public UserDTO? AprobadoPor { get; set; } // Usuario administrador

        // Relaciones

        [JsonPropertyName("horarioId")]
        public int HorarioId { get; set; }

        [JsonPropertyName("horario")]
        public HorarioDTO Horario { get; set; }

    }
}
