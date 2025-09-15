using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.ProductoDTOs
{
    public class CreateProductoDTO
    {
        [Required(ErrorMessage = "nombre is required")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "precio is required")]
        public decimal Precio { get; set; }
    }
}
