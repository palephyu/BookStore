using BookStoreSystem.Models;

namespace BookStoreSystem.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllWithReviewsAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book?> GetByIdWithReviewsAsync(int id);
        Task CreateAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);
    }
}
