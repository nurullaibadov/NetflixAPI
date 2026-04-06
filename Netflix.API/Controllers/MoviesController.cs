using Microsoft.AspNetCore.Mvc;
using Netflix.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace Netflix.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        public MoviesController(IMovieService movieService) => _movieService = movieService;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _movieService.GetAllMoviesAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) => Ok(await _movieService.GetMovieByIdAsync(id));
    }
}
