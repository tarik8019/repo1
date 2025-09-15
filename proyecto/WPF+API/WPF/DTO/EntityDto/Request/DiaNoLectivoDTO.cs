using System.Text.Json.Serialization;


namespace WPF.DTO.EntityDto.Request
{
    public class DiaNoLectivoDTO
    {


        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("motivo")]
        public string? Motivo { get; set; } 
    }
}
