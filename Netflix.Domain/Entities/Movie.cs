namespace Netflix.Domain.Entities
{
    public class Movie : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public int ReleaseYear { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
