using LoginMvcMariaDb.Models;

namespace LoginMvcMariaDb.Services
{
    public interface IAuthService
    {
        Task<LoginResultado> ValidarLoginAsync(string usuarioEmail, string password);
    }
}