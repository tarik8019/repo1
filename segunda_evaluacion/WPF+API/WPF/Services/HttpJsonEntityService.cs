using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.Services
{
    public class HttpJsonEntityService<T> : IHttpJsonEntityProvider<T> where T : class
    {
        private readonly ITokenService _tokenService;
        private readonly HttpClient _httpClient;
        private readonly ILogger<HttpJsonEntityService<T>> _logger;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public HttpJsonEntityService(
            ITokenService tokenService,
            HttpClient httpClient,
            ILogger<HttpJsonEntityService<T>> logger)
        {
            _tokenService = tokenService;
            _httpClient = httpClient;
            _logger = logger;
        }

        private async Task<HttpClient> CreateClientAsync()
        {
            var token = await _tokenService.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            return _httpClient;
        }

        private string BuildFullUrl(string path)
        {
            return $"{Constantes.BASE_URL.TrimEnd('/')}/{path.TrimStart('/')}";
        }

        private async Task<T?> DeserializeEntityAsync(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            try
            {
                return JsonSerializer.Deserialize<T>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deserializando entidad.");
                return default;
            }
        }


        private async Task<IEnumerable<T>> DeserializeEntityListAsync(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            try
            {
                var list = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);
                return list ?? Enumerable.Empty<T>();
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error deserializando lista de entidades");
                return Enumerable.Empty<T>();
            }
        }


        public async Task<IEnumerable<T>> GetAsync(string path)
        {
            try
            {
                var client = await CreateClientAsync();
                var fullUrl = BuildFullUrl(path);
                var response = await client.GetAsync(fullUrl);
                return await DeserializeEntityListAsync(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en GetAsync");
                return Enumerable.Empty<T>();
            }
        }

        public async Task<T?> GetByIdAsync(string path)
        {
            try
            {
                var client = await CreateClientAsync();
                var fullUrl = BuildFullUrl(path);
                var response = await client.GetAsync(fullUrl);
                return await DeserializeEntityAsync(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en GetByIdAsync");
                return default;
            }
        }

        public async Task<T?> PostAsync(string path, T data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var client = await CreateClientAsync();
                var fullUrl = BuildFullUrl(path);
                var response = await client.PostAsync(fullUrl, content);

                return await DeserializeEntityAsync(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en PostAsync");
                return default;
            }
        }

        public async Task<T?> PutAsync(string path, T data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var client = await CreateClientAsync();
                var fullUrl = BuildFullUrl(path);
                var response = await client.PutAsync(fullUrl, content);

                var responseContent = await response.Content.ReadAsStringAsync();

                MessageBox.Show($"PUT Response Status: {response.StatusCode}\nContent:\n{responseContent}", "Depuración");

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("La actualización falló en el servidor.", "Error");
                    return default;
                }

                var resultado = JsonSerializer.Deserialize<T>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Excepción en PutAsync: {ex.Message}", "Error");
                return default;
            }
        }


        public async Task<bool> DeleteAsync(string path)
        {
            try
            {
                var client = await CreateClientAsync();
                var fullUrl = BuildFullUrl(path);

                var response = await client.DeleteAsync(fullUrl);

                if (!response.IsSuccessStatusCode)
                {

                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error en eliminación: {response.StatusCode} - {response.ReasonPhrase}\nDetalles: {errorContent}");

                    _logger.LogWarning("DELETE {Url} devolvió {Code}", fullUrl, response.StatusCode);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en DeleteAsync");
                return false;
            }
        }




    }
}
