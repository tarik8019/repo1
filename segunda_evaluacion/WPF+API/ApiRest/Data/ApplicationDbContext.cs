using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ApiRest.Models.Entity;

namespace ApiRest.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductoEntity>()
       .Property(p => p.Precio)
       .HasPrecision(18, 2);

            // Relación Usuario-Pedido (1:N)
            modelBuilder.Entity<PedidoEntity>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Pedido-Producto (N:N)
            modelBuilder.Entity<PedidoEntity>()
                .HasMany(p => p.Productos)
                .WithMany(p => p.Pedidos)
                .UsingEntity(j => j.ToTable("PedidoProducto")); // tabla intermedia



        }
        //Add models here
        public DbSet<ProductoEntity> Productos { get; set; }
        public DbSet<PedidoEntity> Pedidos { get; set; }
        public DbSet<UsuarioEntity> Usuarios { get; set; }

    }
}
