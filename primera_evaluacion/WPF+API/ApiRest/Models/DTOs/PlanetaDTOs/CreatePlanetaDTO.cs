using System.ComponentModel.DataAnnotations;

namespace ApiRest.Models.DTOs.PedidoDTOs
{
    public class CreatePlanetaDTO
    {
        [Required(ErrorMessage = "mane is required")]
      
        public string Name { get; set; }

        [Required(ErrorMessage = "distance is required")]
        public int Distance { get; set; }

        [Required(ErrorMessage = "type is required")]
        public string PlanetType { get; set; }

        [Required(ErrorMessage = "atmosphere is required")]
        public string Atmosphere { get; set; }

        [Required(ErrorMessage = "temperature is required")]
        public int Temperature { get; set; }

        [Required(ErrorMessage = "imageName is required")]
        public string ImageName { get; set; }

    }
}
