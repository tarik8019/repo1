using ApiRest.Models.DTOs.UserDto;
using ApiRest.Models.Entity;

namespace ApiRest.Repository.IRepository
{
    public interface IUserRepository
    {
        ICollection<AppUser> GetUsers();
        AppUser GetUser(string id);
        bool IsUniqueUser(string userName);
        Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto);
        Task<UserLoginResponseDto> Register(UserRegistrationDto userRegistrationDto);
        bool DeleteUser(string id);
        Task<UserLoginResponseDto?> GoogleLogin(string idToken);



    }
}
