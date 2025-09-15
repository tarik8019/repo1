using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.DiaNoLectivoDTO
{
    public class CreateDiaNoLectivoDTO
    {
        [Required]
        public DateTime Fecha { get; set; }

        public string? Motivo { get; set; }
    }

}
