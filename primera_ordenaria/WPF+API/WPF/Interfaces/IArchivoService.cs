namespace WPF.Interfaces
{
    public interface IArchivoService<T> where T : class
    {
        Task<bool> ExportarDesdeApiAsync(string rutaApi, string rutaArchivoLocal);
        Task<bool> ImportarDesdeArchivoAsync(string rutaApi, string rutaArchivoLocal);
        Task<List<T>> LeerDesdeFicheroAsync(string rutaArchivo);
        Task<bool> GuardarEnFicheroAsync(IEnumerable<T> datos, string rutaArchivo);
    }
}
