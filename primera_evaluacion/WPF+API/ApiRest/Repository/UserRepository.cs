using ApiRest.Models.DTOs.UserDto;
using ApiRest.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiRest.Models.Entity;

namespace ApiRest.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly string secretKey;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly int TokenExpirationDays = 7;

        public UserRepository( IConfiguration config,
            UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
       
            secretKey = config.GetValue<string>("ApiSettings:SecretKey");
            _userManager = userManager;
            _roleManager = roleManager;
        
        }

      
        public AppUser GetUser(string id)
        {
            return _userManager.Users.FirstOrDefault(user => user.Id == id);
        }

       
        public ICollection<AppUser> GetUsers()
        {
            return _userManager.Users.OrderBy(user => user.Nombre).ToList();
        }

        public bool IsUniqueUser(string email)
        {
            return !_userManager.Users.Any(user => user.Email == email);
        }
        public async Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto)
        {
            var user = await _userManager.FindByEmailAsync(userLoginDto.email);
            if (user == null)
                return new UserLoginResponseDto { Token = "", User = null };

            bool isValid = await _userManager.CheckPasswordAsync(user, userLoginDto.Password);

            if (!isValid)
                return new UserLoginResponseDto { Token = "", User = null };

            var roles = await _userManager.GetRolesAsync(user);

            var tokenHandler = new JwtSecurityTokenHandler();

            if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32)
                throw new ArgumentException("The secret key must be at least 32 characters long.");

            var key = Encoding.ASCII.GetBytes(secretKey);

            var claimsList = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Email ?? ""),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
    };

            var firstRole = roles.FirstOrDefault();
            if (!string.IsNullOrEmpty(firstRole))
            {
                claimsList.Add(new Claim(ClaimTypes.Role, firstRole));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claimsList),
                Expires = DateTime.UtcNow.AddDays(TokenExpirationDays),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var jwtToken = tokenHandler.CreateToken(tokenDescriptor);

            return new UserLoginResponseDto
            {
                Token = tokenHandler.WriteToken(jwtToken),
                User = user
            };
        }


        public async Task<UserLoginResponseDto?> Register(UserRegistrationDto userRegistrationDto)
        {
            var user = new AppUser
            {
                UserName = userRegistrationDto.Email,
                Nombre = userRegistrationDto.Nombre,
                Email = userRegistrationDto.Email,
                NormalizedEmail = userRegistrationDto.Email.ToUpper(),
            };

            var result = await _userManager.CreateAsync(user, userRegistrationDto.Password);
            if (!result.Succeeded)
            {
                return null;
            }

            // Por defecto, podría asignar un rol básico:
            if (!await _roleManager.RoleExistsAsync(userRegistrationDto.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(userRegistrationDto.Role));
            }

            await _userManager.AddToRoleAsync(user, userRegistrationDto.Role);

            return new UserLoginResponseDto
            {
                User = user
            };
        }


        public bool DeleteUser(string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            if (user == null)
                return false;

            var result = _userManager.DeleteAsync(user).Result;
            return result.Succeeded;
        }

        public async Task<bool> UpdateUser(UserRegistrationDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.Id);
            if (user == null) return false;

            // Actualiza propiedades básicas
            user.Nombre = dto.Nombre;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.NormalizedEmail = dto.Email.ToUpperInvariant();
            user.NormalizedUserName = dto.Email.ToUpperInvariant();

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded) return false;

            // Cambiar contraseña si se proporciona
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, dto.Password);
                if (!resetResult.Succeeded) return false;
            }

            // Cambiar rol si se proporciona
            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                if (currentRoles.Any())
                    await _userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!await _roleManager.RoleExistsAsync(dto.Role))
                    await _roleManager.CreateAsync(new IdentityRole(dto.Role));

                await _userManager.AddToRoleAsync(user, dto.Role);
            }

            return true;
        }


    }
}
