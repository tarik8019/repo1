using System.Text.Json.Serialization;

namespace WPF.DTO.EntityDto.Response
{
    public class DiaNoLectivoResponseDTO
    {

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("motivo")]
        public string? Motivo { get; set; } 
    }
}
