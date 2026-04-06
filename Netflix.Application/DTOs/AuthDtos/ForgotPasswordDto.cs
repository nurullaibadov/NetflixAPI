using System.ComponentModel.DataAnnotations;

namespace Netflix.Application.DTOs.AuthDtos
{
    public class ForgotPasswordDto
    {
        [Required][EmailAddress]
        public string Email { get; set; }
    }
    
    public class ResetPasswordDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Token { get; set; }
        [Required][StringLength(100, MinimumLength = 6)]
        public string NewPassword { get; set; }
    }
}
