using System.Text.Json.Serialization;


namespace WPF.DTO.UserDto
{
    public class UserDTO
    {

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }


    }


     
}
