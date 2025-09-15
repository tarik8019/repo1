using WPF.DTO.UserDto;

namespace WPF.Interfaces
{
    public interface IHttpJsonAuthProvider
    { 
        event Action? AuthStateChanged;

        Task<(bool Success, string ErrorMessage)> LoginAsync(LoginDTO dto);

        // Método para verificar si el usuario está autenticado
        bool IsAuthenticated();



    }
}
