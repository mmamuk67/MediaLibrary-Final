using System.ComponentModel.DataAnnotations;

namespace MediaLibrary.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int MediaItemId { get; set; }

        [Required]
        public string ReviewerName { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}