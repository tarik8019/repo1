using Microsoft.Extensions.Logging;
using WPF.Interfaces;

namespace WPF.Services
{
    public class ApiService<T> : IApiService<T> where T : class
    {
        private readonly IHttpJsonEntityProvider<T> _httpJsonEntityProvider;
        private readonly ILogger<ApiService<T>> _logger;

        public ApiService(
            IHttpJsonEntityProvider<T> httpJsonEntityProvider,
            ILogger<ApiService<T>> logger)
        {
            _httpJsonEntityProvider = httpJsonEntityProvider;
            _logger = logger;
        }

        public async Task<IEnumerable<T>> GetAllAsync(string path)
        {
            try
            {
                return await _httpJsonEntityProvider.GetAsync(path)
                       ?? Enumerable.Empty<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista desde el path: {Path}", path);
                return Enumerable.Empty<T>();
            }
        }

        public async Task<T?> GetByIdAsync(int id, string path)
        {
            try
            {
                return await _httpJsonEntityProvider.GetByIdAsync($"{path}/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el elemento con ID {Id} desde el path: {Path}", id, path);
                return null;
            }
        }

        public async Task<T?> PostAsync(T entity, string path)
        {
            if (entity == null)
            {
                _logger.LogWarning("Intento de agregar una entidad nula al path: {Path}", path);
                return null;
            }

            try
            {
                return await _httpJsonEntityProvider.PostAsync(path, entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar un elemento al path: {Path}", path);
                return null;
            }
        }

        public async Task<bool> PutAsync(T entity, string path)
        {
            if (entity == null)
            {
                _logger.LogWarning("Intento de modificar una entidad nula en el path: {Path}", path);
                return false;
            }

            var idProp = typeof(T).GetProperty("Id");
            if (idProp == null)
            {
                _logger.LogWarning("La entidad no tiene una propiedad 'Id'. Path: {Path}", path);
                return false;
            }

            var id = idProp.GetValue(entity);
            if (id == null)
            {
                _logger.LogWarning("No se pudo obtener el valor de 'Id'. Path: {Path}", path);
                return false;
            }

            try
            {
                await _httpJsonEntityProvider.PutAsync($"{path}/{id}", entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al modificar el elemento con ID {Id} en el path: {Path}", id, path);
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id, string path)
        {
            try
            {
           
                return await _httpJsonEntityProvider.DeleteAsync($"{path}/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el elemento con ID {Id} desde el path: {Path}", id, path);
                return false;
            }
        }

    }
}
