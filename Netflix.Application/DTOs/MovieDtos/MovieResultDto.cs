namespace Netflix.Application.DTOs.MovieDtos
{
    public class MovieResultDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public int ReleaseYear { get; set; }
        public string CategoryName { get; set; }
    }
}
