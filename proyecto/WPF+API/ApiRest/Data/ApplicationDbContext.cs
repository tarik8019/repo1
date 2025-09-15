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
      
        }
    
        public DbSet<ReservaEntity> Reservas { get; set; }
        public DbSet<DiaNoLectivoEntity> DiaNoLectivos{ get; set; }
        public DbSet<HorarioEntity> Horarios { get; set; }


    }
}
