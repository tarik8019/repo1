using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.UsuarioDTOs
{
    public class CreateUsuarioDTO
    {

        [Required(ErrorMessage = "nombre is required")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "email is required")]
        public string Email { get; set; }
    
}
}
