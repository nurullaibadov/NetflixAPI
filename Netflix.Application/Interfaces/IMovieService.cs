using System.Collections.Generic;
using System.Threading.Tasks;
using Netflix.Application.DTOs.MovieDtos;

namespace Netflix.Application.Interfaces
{
    public interface IMovieService
    {
        Task<List<MovieResultDto>> GetAllMoviesAsync();
        Task<MovieResultDto> GetMovieByIdAsync(Guid id);
        Task AddMovieAsync(MovieCreateDto dto);
    }
}
