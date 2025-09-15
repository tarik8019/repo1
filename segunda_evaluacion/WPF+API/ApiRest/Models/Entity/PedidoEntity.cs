using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.Entity
{
    public class PedidoEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string UsuarioId { get; set; }
        public AppUser Usuario { get; set; }

        public ICollection<ProductoEntity> Productos { get; set; } = new List<ProductoEntity>();

    }
}
