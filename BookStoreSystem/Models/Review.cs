using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Range(1, 5)] public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        public int BookId { get; set; }
        public Book Book { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
