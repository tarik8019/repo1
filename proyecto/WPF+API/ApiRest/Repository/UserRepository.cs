using ApiRest.Data;
using ApiRest.Models.DTOs.UserDto;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiRest.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly string secretKey;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly int TokenExpirationDays = 7;

        public UserRepository(IConfiguration config, UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager)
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
            var user = await _userManager.FindByEmailAsync(userLoginDto.Email);
            if (user == null)
                return new UserLoginResponseDto { Token = "", User = null };

            bool isValid = await _userManager.CheckPasswordAsync(user, userLoginDto.Password);

            if (!isValid)
            {
                return new UserLoginResponseDto { Token = "", User = null };
            }

            var roles = await _userManager.GetRolesAsync(user);

            var tokenHandler = new JwtSecurityTokenHandler();

            if (secretKey.Length < 32)
                throw new ArgumentException("The secret key must be at least 32 characters long.");

            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
            new Claim(ClaimTypes.Name, user.Email),
            // con esta linea añadimos solo un role al usuario
           // new Claim(ClaimTypes.Role, roles.FirstOrDefault()),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
           
            //  con este linea añadimos multiples roles al usuario
                }.Concat(roles.Select(role => new Claim(ClaimTypes.Role, role)))),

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

     

        public async Task<UserLoginResponseDto?> GoogleLogin(string idToken)
    {
        GoogleJsonWebSignature.Payload payload;

        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(idToken);
        }
        catch (Exception)
        {
            return null;
        }

        var user = _userManager.Users.FirstOrDefault(u => u.Email == payload.Email);

        if (user == null)
        {
            user = new AppUser
            {
                UserName = payload.Email,
                Email = payload.Email,
                Nombre = payload.Name ?? payload.Email, 
                EmailConfirmed = true 
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
                return null;
          
            var angularRole = "profesor"; 
            if (!await _roleManager.RoleExistsAsync(angularRole))
            {
                await _roleManager.CreateAsync(new IdentityRole(angularRole));
            }
            await _userManager.AddToRoleAsync(user, angularRole);
        }

        // Generar JWT igual que en Login tradicional
        var roles = await _userManager.GetRolesAsync(user);

        var tokenHandler = new JwtSecurityTokenHandler();

        if (secretKey.Length < 32)
            throw new ArgumentException("The secret key must be at least 32 characters long.");

        var key = Encoding.ASCII.GetBytes(secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
            }.Concat(roles.Select(role => new Claim(ClaimTypes.Role, role)))),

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

}
}
