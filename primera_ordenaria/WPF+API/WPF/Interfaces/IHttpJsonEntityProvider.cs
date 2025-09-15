namespace WPF.Interfaces
{
    public interface IHttpJsonEntityProvider<T> where T : class
    {
        Task<IEnumerable<T>> GetAsync(string api_url);
        Task<T?> GetByIdAsync(string api_url);
        Task<T?> PostAsync(string path, T data);
        Task<T?> PutAsync(string path, T data);
        Task<bool> DeleteAsync(string path);


    }
}
