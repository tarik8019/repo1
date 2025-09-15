using ApiRest.Utils;
using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.Entity
{
    public class ReservaEntity
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string ProfesorEmail { get; set; } 

        [Required]
        public Estado Estado { get; set; } 

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public DateTime FechaSolicitud { get; set; }
        public string Grupo { get; set; } 

        public string? Comentario { get; set; }

        public string? AprobadoPorId { get; set; }

        public AppUser? AprobadoPor { get; set; } // Usuario administrador

        // Relaciones
        public int HorarioId { get; set; }
        public HorarioEntity Horario { get; set; }
    }

}
