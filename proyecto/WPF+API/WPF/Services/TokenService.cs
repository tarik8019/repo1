using WPF.Interfaces;

namespace WPF.Services
{
    public class TokenService : ITokenService
    {
        private string? _token;

        public Task<string> GetTokenAsync()
        {
  
            return Task.FromResult(_token ?? string.Empty);
        }

        public Task SetTokenAsync(string token)
        {
            _token = token;
            return Task.CompletedTask;
        }

        public Task ClearTokenAsync()
        {
            _token = null;
            return Task.CompletedTask;
        }
    }
}
