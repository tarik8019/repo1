using System.Text.Json.Serialization;

namespace WPF.DTO.EntityDto.Request
{
    public class HorarioDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("horaInicio")]
        public TimeSpan? HoraInicio { get; set; }
        public string HoraInicioFormateada => HoraInicio?.ToString(@"hh\:mm");

        [JsonPropertyName("horaFin")]
        public TimeSpan? HoraFin { get; set; }
        public string HoraFinFormateada => HoraFin?.ToString(@"hh\:mm");

        [JsonPropertyName("diaSemana")]
        public string DiaSemana { get; set; }

        [JsonPropertyName("descripcion")]
        public string? Descripcion { get; set; }

       
    }
}
