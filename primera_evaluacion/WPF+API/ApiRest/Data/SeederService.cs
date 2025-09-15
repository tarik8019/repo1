using ApiRest.Models.Entity;
using Microsoft.AspNetCore.Identity;

namespace ApiRest.Data
{
    public class SeederService
    {

        /*
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public SeederService(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            // Crear roles si no existen
            await CreateRoleIfNotExists("Angular_User");
            await CreateRoleIfNotExists("WPF_User");


            // Crear usuarios
            // Crear usuarios
            await CreateUserIfNotExists(
                nombre: "WPF_DAM",
                email: "wpf.dam@example.com",
                password: "Tarik123!",
                rol: "WPF_User"
            );

            await CreateUserIfNotExists(
                nombre: "Angular_DAM",
                email: "angular.dam@example.com",
                password: "Tarik123!",
                rol: "Angular_User"
            );


        }

        private async Task CreateRoleIfNotExists(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private async Task CreateUserIfNotExists(string nombre, string email, string password, string rol)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser == null)
            {
                var user = new AppUser
                {
                    UserName = email,
                    Email = email,
                    Nombre = nombre,
                    NormalizedEmail = email.ToUpper(),
                    NormalizedUserName = email.ToUpper()
                };

                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, rol);
                }
                else
                {
                   
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"Error creando usuario: {error.Description}");
                    }
                }
            }
        }

        */
    }
}
