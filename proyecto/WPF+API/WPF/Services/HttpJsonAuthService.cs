using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using WPF.DTO;
using WPF.DTO.UserDto;
using WPF.Interfaces;
using WPF.Utils;

namespace MyApp.WPF.Services
{
    public class HttpJsonAuthService : IHttpJsonAuthProvider
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        private readonly ITokenService _tokenService;

        public event Action? AuthStateChanged;

        public HttpJsonAuthService(HttpClient httpClient, ITokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
        }

        private string BuildFullUrl(string path)
        {
            return $"{Constantes.BASE_URL.TrimEnd('/')}/{path.TrimStart('/')}";
        }



        public async Task<(bool Success, string ErrorMessage)> LoginAsync(LoginDTO dto)
        {
            var url = BuildFullUrl(Constantes.LOGIN_PATH);
            //MessageBox.Show($"URL: {url}");

            //MessageBox.Show($"Email: {dto.Email}");
            //MessageBox.Show($"Password: {dto.Password}");
            //var json = JsonSerializer.Serialize(dto, _jsonOptions);
            //MessageBox.Show(json);


            var response = await _httpClient.PostAsJsonAsync(url, dto);
           // MessageBox.Show($"Status code: {(int)response.StatusCode} - {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                return (false, "No se pudo conectar con el servidor.");
            }

            

            var apiResponse = await response.Content.ReadFromJsonAsync<ResponseApi<LoginResponseDto>>(_jsonOptions);
            

            if (apiResponse == null)
                return (false, "Error al procesar la respuesta del servidor.");

            if (!apiResponse.IsSuccess)
            {
                string mensajeError = apiResponse.ErrorMessages.Any()
                    ? string.Join("\n", apiResponse.ErrorMessages)
                    : "Credenciales incorrectas.";
                return (false, mensajeError);
            }

            if (apiResponse.Result == null || string.IsNullOrWhiteSpace(apiResponse.Result.Token))
            {
                return (false, "Token inválido en la respuesta del servidor.");
            }

            await _tokenService.ClearTokenAsync();
            await _tokenService.SetTokenAsync(apiResponse.Result.Token);

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiResponse.Result.Token);

            AuthStateChanged?.Invoke();
            return (true, string.Empty);
        }


        public bool IsAuthenticated()
        {
            return _httpClient.DefaultRequestHeaders.Authorization != null;
        }

       
    }
}
