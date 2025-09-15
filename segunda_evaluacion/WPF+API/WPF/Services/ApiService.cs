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
                return await _httpJsonEntityProvider.GetAsync(path) ?? new List<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista desde el path: {Path}", path);
                return new List<T>();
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
            try
            {
                if (entity == null)
                {
                    _logger.LogWarning("Intento de agregar una entidad nula al path: {Path}", path);
                    return default;
                }

                return await _httpJsonEntityProvider.PostAsync(path, entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar un elemento al path: {Path}", path);
                return default;
            }
        }

        public async Task<T?> PutAsync(T entity, string path)
        {
            try
            {
                if (entity == null)
                {
                    _logger.LogWarning("Intento de modificar una entidad nula en el path: {Path}", path);
                    return default;
                }

                var id = entity.GetType().GetProperty("Id")?.GetValue(entity);
                if (id == null)
                {
                    _logger.LogWarning("No se pudo obtener la propiedad 'Id' de la entidad en el path: {Path}", path);
                    return default;
                }

                var updatedEntity = await _httpJsonEntityProvider.PutAsync($"{path}/{id}", entity);
                return updatedEntity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al modificar el elemento en el path: {Path}", path);
                return default;
            }
        }


        public async Task<bool> DeleteAsync(int id, string path)
        {
            try
            {
                await _httpJsonEntityProvider.DeleteAsync($"{path}/{id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el elemento con ID {Id} desde el path: {Path}", id, path);
                return false;
            }
        }
    }
}
