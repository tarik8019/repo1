using ApiRest.Utils;
using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.ReservaDTO
{
   
        public class CreateReservaDTO
        {
            [Required]
            [EmailAddress]
            //[RegularExpression(@"^[a-zA-Z0-9._%+-]+@iescomercio\.com$", ErrorMessage = "Solo se permiten correos de iescomercio.com")]
        public string ProfesorEmail { get; set; } = string.Empty;

        public string Grupo { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public int HorarioId { get; set; }

        public string? Comentario { get; set; }

        public Estado Estado  { get; set; }
    }

    }
