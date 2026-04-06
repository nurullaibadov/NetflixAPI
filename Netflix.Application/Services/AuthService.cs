using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Netflix.Application.DTOs.AuthDtos;
using Netflix.Application.Interfaces;
using Netflix.Domain.Entities;
using Netflix.Infrastructure.Services;

namespace Netflix.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly TokenGenerator _tokenGenerator;

        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, TokenGenerator tokenGenerator)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existUser != null) throw new Exception("Bu email zaten kayitli!");

            var user = new AppUser { FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email, UserName = dto.Email };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) throw new Exception(string.Join(",", result.Errors.Select(x => x.Description)));

            await _userManager.AddToRoleAsync(user, "Member");
            var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "Member";
            return _tokenGenerator.GenerateToken(user, role);
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw new Exception("Kullanici bulunamadi!");

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded) throw new Exception("Sifre yanlis!");

            var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "Member";
            return _tokenGenerator.GenerateToken(user, role);
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw new Exception("Email sisteme kayitli degil!");
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            Console.WriteLine($"SIFRE SIFIRLAMA TOKEN: {token} - EMAIL: {dto.Email}");
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw new Exception("Kullanici bulunamadi!");
            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded) throw new Exception(string.Join(",", result.Errors.Select(x => x.Description)));
        }
    }
}
