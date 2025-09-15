using System.Text.Json.Serialization;


namespace WPF.DTO.EntityDTOs.PedidoDTOs
{
    public class PlanetaCreateDTO
    {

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
        public string ImageName { get; set; }

        public PlanetaCreateDTO(string name, int distance, string planetType, string atmosphere, int temperature, string imageName)
        {
            Name = name;
            PlanetType = planetType;
            Atmosphere = atmosphere;
            Temperature = temperature;
            Distance = distance;
            ImageName = imageName;
        }



    }
}
