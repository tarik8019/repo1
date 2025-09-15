using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{


    public class UsuarioRepository : GenericRepository<UsuarioEntity>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context, IMemoryCache cache)
        : base(context, cache) { }
    }

}
