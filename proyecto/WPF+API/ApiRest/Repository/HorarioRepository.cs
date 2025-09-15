using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{
    public class HorarioRepository : GenericRepository<HorarioEntity>, IHorarioRepository
    {
        public HorarioRepository(ApplicationDbContext context, IMemoryCache cache)
            : base(context, cache) { }

        public override async Task<ICollection<HorarioEntity>> GetAllAsync()
        {
            if (_cache.TryGetValue(_cacheKey, out ICollection<HorarioEntity> cachedData))
                return cachedData;

            var dataFromDb = await _context.Horarios
                .Include(h => h.Reservas)
                .ToListAsync();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(_cacheExpirationTime));

            _cache.Set(_cacheKey, dataFromDb, cacheOptions);
            return dataFromDb;
        }

        public override async Task<HorarioEntity?> GetAsync(int id)
        {
            if (_cache.TryGetValue(_cacheKey, out ICollection<HorarioEntity> cachedData))
            {
                var entity = cachedData.FirstOrDefault(h => h.Id == id);
                if (entity != null)
                    return entity;
            }

            return await _context.Horarios
                .Include(h => h.Reservas)
                .FirstOrDefaultAsync(h => h.Id == id);
        }
    }
}
