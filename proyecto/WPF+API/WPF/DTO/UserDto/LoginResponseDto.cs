using System.Text.Json.Serialization;


namespace WPF.DTO.UserDto
{
   public class LoginResponseDto
    {
        [JsonPropertyName("user")]
        public UserDTO User { get; set; }

        [JsonPropertyName("token")]
        public string Token { get; set; }
    }
}
