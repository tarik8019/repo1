using ApiRest.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.UserDto
{
    public class UserRegistrationDto
    {
        public string? Id { get; set; } // Solo requerido para actualizar

        [Required(ErrorMessage = "Field required: Nombre")]
        public string Nombre { get; set; }
        
        [Required(ErrorMessage = "Field required: Email")]
        public string Email { get; set; }

        [PasswordValidation]
        public string? Password { get; set; }// opcional para actualizar
        public string? Role { get; set; }// opcional para actualizar

    }
}
