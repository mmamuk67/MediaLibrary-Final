using System.ComponentModel.DataAnnotations;

namespace MediaLibrary.Models
{
    public class MediaItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty; // "Movie", "Music", or "Video Game"

        [Required]
        public string Creator { get; set; } = string.Empty; // Director, Artist, or Developer

        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = "https://via.placeholder.com/300x400?text=No+Cover";

        public List<Review> Reviews { get; set; } = new List<Review>();

        public double AverageRating => Reviews.Any() ? Math.Round(Reviews.Average(r => r.Rating), 1) : 0.0;
    }
}