using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        public string? BookName { get; set; }
        public string? Author { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }

        [Range(0, 10000)] public decimal Price { get; set; }

        public string? CoverImagePath { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
