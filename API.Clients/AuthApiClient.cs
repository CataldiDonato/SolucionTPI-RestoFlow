using DTOs;
using System.Net;

namespace API.Clients
{
    public class AuthApiClient
    {
        // Devuelve el token y el usuario, o null si las credenciales son incorrectas
        public async Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO dto)
        {
            try
            {
                var respuesta = await ApiClient.PostAsync<LoginResponseDTO>("api/auth/login", dto);
                ApiClient.EstablecerToken(respuesta.Token);
                return respuesta;
            }
            catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }
        }

        public void Logout()
        {
            ApiClient.EstablecerToken(null);
        }
    }
}
