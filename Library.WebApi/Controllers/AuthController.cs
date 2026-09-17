using Library.EntityLayer.Identity;
using Library.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;

namespace Library.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class AuthController : ControllerBase
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly TokenService _tokenService;

        public AuthController(UserManager<AppUser> userManager, TokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public class LoginRequest
        {
            public string UserName { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
        public class RefreshTokenRequest
        {
          public string RefreshToken { get; set; } = string.Empty;
        }
        [HttpPost("RefreshToken")]
        public async Task<ActionResult> RefreshToken(RefreshTokenRequest request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);
            if (user == null || user.RefreshTokenEndDate <= DateTime.UtcNow || user.RefreshTokenEndDate == null)
            {
                return Unauthorized("Geçersiz veya süresi dolmuş refresh token.");
            }
            var roles = await _userManager.GetRolesAsync(user);
            var newRefreshToken = _tokenService.CreateRefreshToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenEndDate = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);
            var token = _tokenService.CreateToken(user, roles);
            return Ok(new { token, refreshToken = newRefreshToken });
        }
        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginRequest request)
        {
            
            var user = await _userManager.FindByNameAsync(request.UserName);
            if (user == null) return Unauthorized("Kullanıc adı veya şifre bulunamadı");

            var paswwordValid = await _userManager.CheckPasswordAsync(user,request.Password);
            if (!paswwordValid) return Unauthorized("Kullanıc adı veya şifre bulunamadı");

            var roles = await _userManager.GetRolesAsync(user);
            var refreshToken = _tokenService.CreateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenEndDate = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            var token = _tokenService.CreateToken(user,roles);
           
            return Ok(new {token, refreshToken });
        }
      
    } 
}
