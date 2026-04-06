using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Netflix.Application.DTOs.MovieDtos;
using Netflix.Application.Interfaces;
using Netflix.Domain.Entities;
using Netflix.Domain.Interfaces;

namespace Netflix.Application.Services
{
    public class MovieService : IMovieService
    {
        private readonly IGenericRepository<Movie> _movieRepo;
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IGenericRepository<Movie> movieRepo, IUnitOfWork unitOfWork)
        {
            _movieRepo = movieRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task AddMovieAsync(MovieCreateDto dto)
        {
            var movie = new Movie { Title = dto.Title, Description = dto.Description, CoverImageUrl = dto.CoverImageUrl, VideoUrl = dto.VideoUrl, ReleaseYear = dto.ReleaseYear, CategoryId = dto.CategoryId };
            await _movieRepo.AddAsync(movie);
            await _unitOfWork.SaveAsync();
        }

        public async Task<List<MovieResultDto>> GetAllMoviesAsync()
        {
            var movies = await _movieRepo.GetAllAsync();
            return movies.Select(x => new MovieResultDto { Id = x.Id, Title = x.Title, Description = x.Description, CoverImageUrl = x.CoverImageUrl, VideoUrl = x.VideoUrl, ReleaseYear = x.ReleaseYear, CategoryName = x.Category?.Name ?? "Kategorisiz" }).ToList();
        }

        public async Task<MovieResultDto> GetMovieByIdAsync(Guid id)
        {
            var movie = await _movieRepo.GetByIdAsync(id);
            if (movie == null) throw new Exception("Film bulunamadi!");
            return new MovieResultDto { Id = movie.Id, Title = movie.Title, Description = movie.Description, CoverImageUrl = movie.CoverImageUrl, VideoUrl = movie.VideoUrl, ReleaseYear = movie.ReleaseYear, CategoryName = movie.Category?.Name ?? "Kategorisiz" };
        }
    }
}
