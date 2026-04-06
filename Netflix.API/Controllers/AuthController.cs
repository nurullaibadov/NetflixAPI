using Microsoft.AspNetCore.Mvc;
using Netflix.Application.DTOs.AuthDtos;
using Netflix.Application.Interfaces;

namespace Netflix.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto) => Ok(new { Token = await _authService.RegisterAsync(dto) });

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto) => Ok(new { Token = await _authService.LoginAsync(dto) });

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);
            return Ok("Sifre sifirlama linki email adresine gönderildi (Konsola basildi).");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);
            return Ok("Sifre basariyla sifirlandi.");
        }
    }
}
