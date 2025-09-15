using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.Entity
{
    public class PlanetaEntity
    {
        [Key]
        public string Name { get; set; }

        [Required]
        public int Distance { get; set; }

        [Required]
        public string PlanetType { get; set; }

        [Required]
        public string Atmosphere { get; set; }

        [Required]
        public int Temperature { get; set; }

        [Required]
        public string ImageName { get; set; }


    }
}
