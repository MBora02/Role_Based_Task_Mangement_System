using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Core.Entities;

namespace TaskManagementSystem.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService, IUserService userService)
        {
            _jwtService = jwtService;
            _userService = userService;
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto loginDto)
        {
            var user = _userService.GetByUsername(loginDto.Username);
            if (user == null || user.Password != loginDto.Password)
            {
                return Unauthorized("Invalid username or password");
            }
            var token = _jwtService.GenerateToken(user);
            return Ok(new { Token = token }); 
        }
    }
}
    
