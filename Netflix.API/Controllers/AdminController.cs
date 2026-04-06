using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Netflix.Application.DTOs.MovieDtos;
using Netflix.Application.Interfaces;

namespace Netflix.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMovieService _movieService;
        public AdminController(IMovieService movieService) => _movieService = movieService;

        [HttpPost("add-movie")]
        public async Task<IActionResult> AddMovie([FromBody] MovieCreateDto dto)
        {
            await _movieService.AddMovieAsync(dto);
            return Ok("Film basariyla eklendi.");
        }
    }
}
