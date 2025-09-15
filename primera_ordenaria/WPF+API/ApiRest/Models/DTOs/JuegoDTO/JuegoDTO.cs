namespace ApiRest.Models.DTOs.JuegoDTO
{
    public class JuegoDTO
    {

        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Resultado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public string UsuarioId { get; set; }
    }
}
