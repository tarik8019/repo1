namespace WPF.Interfaces
{
    public interface IApiService<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(string path);
        Task<T?> GetByIdAsync(int id, string path);
        Task<T?> PostAsync(T entity,string path);
        Task<T?> PutAsync(T entity, string path);
        Task<bool> DeleteAsync(int id, string path);
    }
}
