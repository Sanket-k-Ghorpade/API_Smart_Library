using API_Smart_Library.Models;
using API_Smart_Library.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_Smart_Library.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        LoginResponseViewModel IAuthService.Login(LoginViewModel loginViewModel)
        {
            var response = _authRepository.Login(loginViewModel);
            if (response.IsSuccess)
            {
                response.Token = GenerateToken(response.User);
            }
            return response;
        }

        string GenerateToken(User user)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8
                .GetBytes("MySuperSecretKey@1234567891234567890"));
            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.UserEmail),
                new Claim(ClaimTypes.Role, user.UserRole.Role.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim("MyClaim",user.UserPhone)
            };

            var tokenOptions = new JwtSecurityToken(
                issuer: "https://localhost:7200",
                audience: "https://localhost:7200",
                claims: claims,
                expires: DateTime.Now.AddMinutes(20),
                signingCredentials: signingCredentials
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            return tokenString;
        }
    }
}
