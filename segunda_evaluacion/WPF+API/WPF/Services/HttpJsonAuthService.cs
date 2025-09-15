using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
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

        public async Task<bool> RegisterAsync(RegisterDTO dto)
        {
            var url = BuildFullUrl(Constantes.REGISTER_PATH);
            var response = await _httpClient.PostAsJsonAsync(url, dto);
            return response.IsSuccessStatusCode;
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
             MessageBox.Show($"Status code: {(int)response.StatusCode} - {response.StatusCode}");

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


        public async Task<(bool Success, string ErrorMessage)> DeleteAccountAsync(int id)
        {
            var url = BuildFullUrl($"{Constantes.USUARIO_URL}/{id}");
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
                return (false, "Error al eliminar la cuenta.");

            var apiResponse = await response.Content.ReadFromJsonAsync<ResponseApi<object>>(_jsonOptions);

            if (apiResponse == null || !apiResponse.IsSuccess)
                return (false, apiResponse?.ErrorMessages?.FirstOrDefault() ?? "Error desconocido.");

            await _tokenService.ClearTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = null;
            AuthStateChanged?.Invoke();

            return (true, string.Empty);
        }



        public async Task<(bool Success, string ErrorMessage)> UpdateProfileAsync(UserDTO dto, int id)
        {
            var url = BuildFullUrl($"{Constantes.USUARIO_URL}/{id}");
            var response = await _httpClient.PutAsJsonAsync(url, dto);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return (false, $"Error al actualizar el perfil: {response.StatusCode} - {errorContent}");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<ResponseApi<object>>(_jsonOptions);

            if (apiResponse == null || !apiResponse.IsSuccess)
                return (false, apiResponse?.ErrorMessages?.FirstOrDefault() ?? "Error desconocido.");

            return (true, string.Empty);
        }


        /// <summary>
        /// Obtiene todos los usuarios desde la API.
        /// </summary>
        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            try
            {
                var url = BuildFullUrl(Constantes.USUARIO_URL); 
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _ = response.Content; 
                    return new List<UserDTO>();
                }

                var apiResponse = await response.Content.ReadFromJsonAsync<ResponseApi<List<UserDTO>>>(_jsonOptions);
                if (apiResponse == null)
                {
                    return new List<UserDTO>();
                }
                if (!apiResponse.IsSuccess)
                {
                    return new List<UserDTO>();
                }
                return apiResponse.Result ?? new List<UserDTO>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener usuarios: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return new List<UserDTO>();
            }
        }

        /// <summary>
        /// Obtiene un usuario específico por su ID.
        /// </summary>
        public async Task<UserDTO?> GetUserByIdAsync(String id)
        {
            try
            {
                var url = BuildFullUrl($"{Constantes.USUARIO_URL}/{id}");
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var apiResponse = await response.Content.ReadFromJsonAsync<ResponseApi<UserDTO>>(_jsonOptions);
                if (apiResponse == null)
                {
                    return null;
                }
                if (!apiResponse.IsSuccess)
                {
                    return null;
                }
                return apiResponse.Result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener el usuario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

    }
}
