using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{
    public class ReservaRepository : GenericRepository<ReservaEntity>, IReservaRepository
    {
        public ReservaRepository(ApplicationDbContext context, IMemoryCache cache)
            : base(context, cache) { }

        public override async Task<ICollection<ReservaEntity>> GetAllAsync()
        {
            if (_cache.TryGetValue(_cacheKey, out ICollection<ReservaEntity> cachedData))
                return cachedData;

            var dataFromDb = await _context.Reservas
                .Include(r => r.Horario)
                .Include(r => r.AprobadoPor)
                .ToListAsync();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(_cacheExpirationTime));

            _cache.Set(_cacheKey, dataFromDb, cacheOptions);
            return dataFromDb;
        }

        public override async Task<ReservaEntity?> GetAsync(int id)
        {
            if (_cache.TryGetValue(_cacheKey, out ICollection<ReservaEntity> cachedData))
            {
                var entity = cachedData.FirstOrDefault(r => r.Id == id);
                if (entity != null)
                    return entity;
            }

            return await _context.Reservas
                .Include(r => r.Horario)
                .Include(r => r.AprobadoPor)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
