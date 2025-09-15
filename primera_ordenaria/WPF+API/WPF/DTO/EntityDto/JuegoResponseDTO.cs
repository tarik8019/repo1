using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WPF.DTO.EntityDto
{
    public class JuegoResponseDTO
    {

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; }

        [JsonPropertyName("usuarioId")]
        public string UsuarioId { get; set; }

        [JsonPropertyName("resultado")]
        public int Resultado { get; set; }

        [JsonPropertyName("fechaInicio")]
        public string FechaInicio { get; set; }

        [JsonPropertyName("fechaFin")]
        public string FechaFin { get; set; }
    }
}
