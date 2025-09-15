using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiRest.Models.Entity
{
    public class JuegoEntity
    {

            [Key]
            public int Id { get; set; }
            [Required]
            public string Nombre { get; set; }
            public int Resultado { get; set; }
            [Required]
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFin { get; set; }

            // Clave foránea
            public string UsuarioId { get; set; }

            // Propiedad de navegación
            [ForeignKey("UsuarioId")]
            public AppUser Usuario { get; set; }

    }
}
