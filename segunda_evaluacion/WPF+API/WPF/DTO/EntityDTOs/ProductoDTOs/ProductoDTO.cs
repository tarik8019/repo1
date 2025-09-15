using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WPF.DTO.EntityDTOs.ProductoDTOs
{
    public class ProductoDTO
    {

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; }

        [JsonPropertyName("precio")]

        public decimal Precio { get; set; }
    }
}
