using System.Text.Json.Serialization;

namespace WPF.DTO.EntityDTOs.PedidoDTOs
{
    public class PlanetaResponseDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("distance")]
        public int Distance { get; set; }

        [JsonPropertyName("planetType")]
        public string PlanetType { get; set; }

        [JsonPropertyName("atmosphere")]
        public string Atmosphere { get; set; }

        [JsonPropertyName("temperature")]
        public int Temperature { get; set; }

        [JsonPropertyName("imageName")]
        public string ImageName { get; set; } = "Not_found";

       
    }
}