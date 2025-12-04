using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.ViewModels
{
    public class VM_BookCreateEdit
    {
        public int BookId { get; set; }

        [Required]
        public string? BookName { get; set; }

        public string? Author { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        public IFormFile? CoverImage { get; set; }
        public string? ExistingCoverPath { get; set; }
    }
}
