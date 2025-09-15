using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.JuegoDTO
{
    public class CreateJuegoDTO
    {
        [Required(ErrorMessage = "nombre is required")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "resultado is required")]
        public int Resultado { get; set; }

        [Required(ErrorMessage = "fechaInicio is required")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "fechaFin is required")]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "usuarioId is required")]
        public string UsuarioId { get; set; }
    }
}
