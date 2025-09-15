using ApiRest.Models.Entity;

namespace ApiRest.Repository.IRepository
{
    public interface IPedidoRepository : IRepository<PedidoEntity>
    {
        Task<List<ProductoEntity>> GetProductosByIdsAsync(List<int> productoIds);
    }
}
