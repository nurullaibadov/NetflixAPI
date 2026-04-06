using System.ComponentModel.DataAnnotations;

namespace Netflix.Application.DTOs.AuthDtos
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email bos geçilemez")]
        [EmailAddress(ErrorMessage = "Geçerli bir email girin")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Sifre bos geçilemez")]
        public string Password { get; set; }
    }
}
