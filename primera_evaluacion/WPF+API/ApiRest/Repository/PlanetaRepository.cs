using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{


    public class PlanetaRepository : GenericRepository<PlanetaEntity>, IPlanetaRepository
    {
        public PlanetaRepository(ApplicationDbContext context, IMemoryCache cache)
            : base(context, cache) { }

    }

}
