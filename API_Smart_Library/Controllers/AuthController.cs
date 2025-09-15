using API_Smart_Library.Models;
using API_Smart_Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel login)
        {
            LoginResponseViewModel response;
            if (ModelState.IsValid)
            {
                response = _authService.Login(login);
                if (response.User != null)
                {
                    return Ok(response.Token);
                }
                return Unauthorized();
            }
            return BadRequest();
        }
    }
}
