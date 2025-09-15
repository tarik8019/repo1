using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.Entity
{
    public class DiaNoLectivoEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        public string? Motivo { get; set; } // Ej: Día de la Constitución
    }

}
