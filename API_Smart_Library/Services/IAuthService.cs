using API_Smart_Library.Models;

namespace API_Smart_Library.Services
{
    public interface IAuthService
    {
        LoginResponseViewModel Login(LoginViewModel loginViewModel);

    }
}
