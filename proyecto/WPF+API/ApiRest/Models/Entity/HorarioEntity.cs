using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiRest.Models.Entity
{
    public class HorarioEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [Required]
        public string DiaSemana { get; set; } 

        public string? Descripcion { get; set; } 

        // Relaciones
        [JsonIgnore]
        public ICollection<ReservaEntity> Reservas { get; set; }
    }

}
