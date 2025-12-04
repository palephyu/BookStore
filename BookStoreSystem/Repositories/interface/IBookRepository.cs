using BookStoreSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookStoreSystem.Repositories
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<IEnumerable<Book>> GetAllWithReviewsAsync();
        Task<Book?> GetByIdWithReviewsAsync(int id);
    }
}
