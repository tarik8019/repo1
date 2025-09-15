using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{


    public class ProductoRepository : GenericRepository<ProductoEntity>, IProductoRepository
    {
        public ProductoRepository(ApplicationDbContext context, IMemoryCache cache)
        : base(context, cache) { }
    }

}
