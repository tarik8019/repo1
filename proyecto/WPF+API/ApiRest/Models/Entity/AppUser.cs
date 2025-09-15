using Microsoft.AspNetCore.Identity;

namespace ApiRest.Models.Entity
{
    public class AppUser : IdentityUser
    {
        public string Nombre { get; set; }


        public ICollection<ReservaEntity> ReservasAprobadas { get; set; }
    }
}
