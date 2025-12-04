using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.ViewModels
{
    public class VM_ReviewCreate
    {
        public int BookId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}
