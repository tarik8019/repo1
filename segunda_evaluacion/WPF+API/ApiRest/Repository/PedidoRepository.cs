using ApiRest.Data;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ApiRest.Repository
{


    public class PedidoRepository : GenericRepository<PedidoEntity>, IPedidoRepository
    {
        public PedidoRepository(ApplicationDbContext context, IMemoryCache cache)
            : base(context, cache) { }

        public async Task<List<ProductoEntity>> GetProductosByIdsAsync(List<int> productoIds)
        {
            return await _context.Productos
                                 .Where(p => productoIds.Contains(p.Id))
                                 .ToListAsync();
        }

        public override async Task<ICollection<PedidoEntity>> GetAllAsync()
        {
            if (_cache.TryGetValue(_cacheKey, out ICollection<PedidoEntity> cachedData))
                return cachedData;

            var dataFromDb = await _dbSet
                .Include(p => p.Usuario)      // Usuario relacionado
                .Include(p => p.Productos)    // Productos relacionados al pedido
                .ToListAsync();

            _cache.Set(_cacheKey, dataFromDb, new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(_cacheExpirationTime)));

            return dataFromDb;
        }

        public override async Task<bool> CreateAsync(PedidoEntity entity)
        {

            var productoIds = entity.Productos.Select(p => p.Id).ToList();

            var productos = await GetProductosByIdsAsync(productoIds);


            entity.Productos = productos;

            await _dbSet.AddAsync(entity);
            return await Save();
        }


        public override async Task<bool> UpdateAsync(PedidoEntity pedido)
        {
            var pedidoExistente = await _dbSet
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == pedido.Id);

            if (pedidoExistente == null)
                return false;

            pedidoExistente.Fecha = pedido.Fecha;
            pedidoExistente.UsuarioId = pedido.UsuarioId;

            var productoIdsNuevos = pedido.Productos.Select(p => p.Id).ToList();

            var productosParaRemover = pedidoExistente.Productos
                .Where(p => !productoIdsNuevos.Contains(p.Id))
                .ToList();

            foreach (var p in productosParaRemover)
                pedidoExistente.Productos.Remove(p);

            foreach (var prodNuevo in pedido.Productos)
            {
                if (!pedidoExistente.Productos.Any(p => p.Id == prodNuevo.Id))
                {
                    pedidoExistente.Productos.Add(prodNuevo);
                }

            }

            return await Save();
        }


    }

}
