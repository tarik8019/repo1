using ApiRest.Models.DTOs.ProductoDTOs;

namespace ApiRest.Models.DTOs.PedidoDTOs
{
    public class PedidoDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string UsuarioId { get; set; }

        public List<ProductoDTO> Productos { get; set; }
    }
}
