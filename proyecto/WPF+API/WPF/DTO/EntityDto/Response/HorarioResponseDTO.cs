using System.Text.Json.Serialization;
namespace WPF.DTO.EntityDto.Response
{
    public class HorarioResponseDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("horaInicio")]
        public TimeSpan? HoraInicio { get; set; }

        [JsonPropertyName("horaFin")]
        public TimeSpan? HoraFin { get; set; }

        [JsonPropertyName("diaSemana")]
        public string DiaSemana { get; set; } 

        [JsonPropertyName("descripcion")]
        public string? Descripcion { get; set; } 

        // Relaciones

        [JsonPropertyName("reservas")]
        public ICollection<ReservaResponseDTO> Reservas { get; set; }
    }
}
