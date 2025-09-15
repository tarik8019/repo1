using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiRest.Models.Entity
{
    public class ProductoEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public decimal Precio { get; set; }
      
        //[JsonIgnore]
        public ICollection<PedidoEntity> Pedidos { get; set; } = new List<PedidoEntity>();

    }

}
