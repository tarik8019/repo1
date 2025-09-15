using System.IdentityModel.Tokens.Jwt;

namespace WPF.Utils
{
    public static class JwtHelper
    {
        public static Guid GetUserIdFromToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            // Cambiar aquí según cómo se llama el claim que contiene el Guid del usuario
            var userIdClaim = jwt.Claims.FirstOrDefault(c => c.Type == "nameid" || c.Type == "sub" || c.Type == "userid");

            if (Guid.TryParse(userIdClaim?.Value, out var userId))
            {
                return userId;
            }

            throw new Exception("No se pudo extraer un GUID válido del token JWT.");
        }
    }
}
