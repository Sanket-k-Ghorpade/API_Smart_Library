using API_Smart_Library.Models;

namespace API_Smart_Library.Repositories
{
    public interface IAuthRepository
    {
        LoginResponseViewModel Login(LoginViewModel loginViewModel);
    }
}
