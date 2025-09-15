namespace ApiRest.Models.DTOs.PedidoDTOs
{
    public class PlanetaDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Distance { get; set; }
        public string PlanetType { get; set; }
        public string Atmosphere { get; set; }
        public int Temperature { get; set; }
        public string ImageName { get; set; }
    }
}
