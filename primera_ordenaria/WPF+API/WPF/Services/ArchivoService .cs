using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using WPF.Interfaces;
using WPF.Utils;

namespace WPF.Services
{
    public class ArchivoService<T> : IArchivoService<T> where T : class
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenService _tokenService;

        public ArchivoService(HttpClient httpClient, ITokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;
        }

        private async Task<HttpClient> CreateClientAsync()
        {
            var token = await _tokenService.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return _httpClient;
        }

        private string BuildFullUrl(string path) =>
            $"{Constantes.BASE_URL.TrimEnd('/')}/{path.TrimStart('/')}";

        /// <summary>
        /// Descarga el archivo JSON desde la API y lo guarda localmente.
        /// </summary>
        public async Task<bool> ExportarDesdeApiAsync(string rutaApi, string rutaArchivoLocal)
        {
            try
            {
                var client = await CreateClientAsync();
                var response = await client.GetAsync(BuildFullUrl(rutaApi));

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error al exportar desde API.\nCódigo: {response.StatusCode}\nDetalles: {error}");
                    return false;
                }

                var contenido = await response.Content.ReadAsStringAsync();
                await File.WriteAllTextAsync(rutaArchivoLocal, contenido);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la exportación desde API: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Lee un archivo JSON local y lo envía al endpoint de importación.
        /// </summary>
        public async Task<bool> ImportarDesdeArchivoAsync(string rutaApi, string rutaArchivoLocal)
        {
            try
            {
                if (!File.Exists(rutaArchivoLocal))
                {
                    MessageBox.Show("El archivo no existe.");
                    return false;
                }

                var json = await File.ReadAllTextAsync(rutaArchivoLocal);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var client = await CreateClientAsync();
                var response = await client.PostAsync(BuildFullUrl(rutaApi), content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error al importar datos.\nCódigo: {response.StatusCode}\nDetalles: {error}");
                    return false;
                }

                MessageBox.Show("Importación exitosa.");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la importación desde archivo: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Solo para uso local: Lee un archivo JSON y lo convierte a lista.
        /// </summary>
        public async Task<List<T>> LeerDesdeFicheroAsync(string rutaArchivo)
        {
            try
            {
                using var stream = File.OpenRead(rutaArchivo);
                var datos = await JsonSerializer.DeserializeAsync<List<T>>(stream);
                return datos ?? new List<T>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo JSON: {ex.Message}");
                return new List<T>();
            }
        }

        /// <summary>
        /// Solo para uso local: Guarda una lista de objetos como JSON en disco.
        /// </summary>
        public async Task<bool> GuardarEnFicheroAsync(IEnumerable<T> datos, string rutaArchivo)
        {
            try
            {
                using var stream = File.Create(rutaArchivo);
                await JsonSerializer.SerializeAsync(stream, datos, new JsonSerializerOptions { WriteIndented = true });
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo JSON: {ex.Message}");
                return false;
            }
        }
    }
}
