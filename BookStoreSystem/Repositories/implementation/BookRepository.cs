using Microsoft.EntityFrameworkCore;
using BookStoreSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookStoreSystem.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(BookStoreDbContext context) : base(context) { }

        public async Task<IEnumerable<Book>> GetAllWithReviewsAsync()
        {
            return await _dbSet.Include(b => b.Reviews).ToListAsync();
        }

        public async Task<Book?> GetByIdWithReviewsAsync(int id)
        {
            return await _dbSet.Include(b => b.Reviews).FirstOrDefaultAsync(b => b.BookId == id);
        }
    }
}
