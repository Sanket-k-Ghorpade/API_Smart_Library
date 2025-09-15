using API_Smart_Library.Data;
using API_Smart_Library.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Smart_Library.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        LoginResponseViewModel IAuthRepository.Login(LoginViewModel login)
        {
            var user = _context.Users.Include(u => u.UserRole)
                .FirstOrDefault(u => u.UserName == login.UserName && u.Password == login.Password);

            LoginResponseViewModel response;
            if (user != null)
            {
                //GenerateToken
                response = new LoginResponseViewModel { IsSuccess = true, User = user, Token = "" };
                return response;
            }
            response = new LoginResponseViewModel { IsSuccess = false, User = null, Token = "" };
            return response;
        }
    }
}
