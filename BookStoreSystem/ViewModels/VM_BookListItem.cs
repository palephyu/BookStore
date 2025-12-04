namespace BookStoreSystem.ViewModels
{
    public class VM_BookListItem
    {
        public int BookId { get; set; }
        public string? BookName { get; set; }
        public string? Author { get; set; }
        public decimal Price { get; set; }
        public string? CoverImagePath { get; set; }
        public double AverageRating { get; set; }
    }
}
