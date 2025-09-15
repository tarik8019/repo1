using System.Text.Json.Serialization;


namespace WPF.DTO.EntityDto
{
    public class JuegoDTO
    {
       
        [JsonPropertyName("nombre")]
        public string Nombre { get; set; }

        [JsonPropertyName("usuarioId")]
        public Guid UsuarioId { get; set; }

        [JsonPropertyName("resultado")]
        public int Resultado { get; set; }

        [JsonPropertyName("fechaInicio")]
        public DateTime FechaInicio { get; set; }

        [JsonPropertyName("fechaFin")]
        public DateTime FechaFin { get; set; }

    }
}
