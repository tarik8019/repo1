using WPF.DTO.UserDto;

namespace WPF.Interfaces
{
    public interface IHttpJsonAuthProvider
    {
        event Action? AuthStateChanged;
        Task<bool> RegisterAsync(RegisterDTO dto);
        Task<(bool Success, string ErrorMessage)> LoginAsync(LoginDTO dto);

        // Método para verificar si el usuario está autenticado
        bool IsAuthenticated();
        Task<(bool Success, string ErrorMessage)> UpdateProfileAsync(UserDTO dto, int id);
        Task<(bool Success, string ErrorMessage)> DeleteAccountAsync(int id);

        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task<UserDTO?> GetUserByIdAsync(String id);

    }
}
