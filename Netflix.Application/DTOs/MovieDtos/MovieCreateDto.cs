using System.ComponentModel.DataAnnotations;

namespace Netflix.Application.DTOs.MovieDtos
{
    public class MovieCreateDto
    {
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public string CoverImageUrl { get; set; }
        [Required]
        public string VideoUrl { get; set; }
        public int ReleaseYear { get; set; }
        public Guid CategoryId { get; set; }
    }
}
