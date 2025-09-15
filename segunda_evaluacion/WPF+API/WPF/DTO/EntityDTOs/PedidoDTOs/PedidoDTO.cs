using System.Text.Json.Serialization;


namespace WPF.DTO.EntityDTOs.PedidoDTOs
{
    public class PedidoDTO
    {

     

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("usuarioId")]
        public String UsuarioId { get; set; }

        [JsonPropertyName("productoIds")]
        public List<int> ProductoIds { get; set; }
    }
}
