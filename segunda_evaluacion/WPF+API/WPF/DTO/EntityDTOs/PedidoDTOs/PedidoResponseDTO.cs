using System.Text.Json.Serialization;
using WPF.DTO.EntityDTOs.ProductoDTOs;

namespace WPF.DTO.EntityDTOs.PedidoDTOs
{
    public class PedidoResponseDTO
    {

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("fecha")]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("usuarioId")]
        public string UsuarioId { get; set; }

        [JsonPropertyName("productos")]
        public List<ProductoResponseDTO> Productos { get; set; } = new List<ProductoResponseDTO>();

    }
}

