using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.PedidoDTOs
{
    public class CreatePedidoDTO
    {


        [Required(ErrorMessage = "fecha is required")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "usuarioId is required")]
        public String UsuarioId { get; set; }

        // IDs de los productos incluidos en el pedido
        [Required(ErrorMessage = "productoId is required")]
        public List<int> ProductoIds { get; set; }
    }
}
