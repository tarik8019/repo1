using Microsoft.AspNetCore.Identity;

namespace ApiRest.Models.Entity
{
    public class AppUser : IdentityUser
    {
        public string Nombre { get; set; }

        // Propiedad de navegación inversa
        public ICollection<JuegoEntity> Juegos { get; set; } = new List<JuegoEntity>();

    }
}
