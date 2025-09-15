using ApiRest.Models.DTOs.HorarioDTO;
using ApiRest.Utils;
using System.Text.Json.Serialization;
using ApiRest.Models.DTOs.UserDto;

namespace ApiRest.Models.DTOs.ReservaDTO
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

        [JsonPropertyName("fechaSolicitud")]
        public DateTime FechaSolicitud { get; set; }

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
        public HorarioResponseDTO Horario { get; set; }
    }
}

