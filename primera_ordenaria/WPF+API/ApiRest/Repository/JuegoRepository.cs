using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{
   

        public class JuegoRepository : GenericRepository<JuegoEntity>, IJuegoRepository
        {
            public JuegoRepository(ApplicationDbContext context, IMemoryCache cache)
            : base(context, cache) { }
        }
    
}
