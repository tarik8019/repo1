using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.UserDto
{
    public class UserLoginDto
    {
        [Required(ErrorMessage = "Field required: email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Field required: password")]      
        public string Password { get; set; }


    }
}
