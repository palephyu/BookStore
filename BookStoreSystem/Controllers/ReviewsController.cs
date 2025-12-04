using Microsoft.AspNetCore.Mvc;
using BookStoreSystem.ViewModels;

using BookStoreSystem.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BookStoreSystem.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly BookStoreDbContext _context;

        public ReviewsController(BookStoreDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VM_ReviewCreate vm)
        {
            if (!ModelState.IsValid) return RedirectToAction("Details", "Books", new { id = vm.BookId });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var review = new Review
            {
                BookId = vm.BookId,
                Rating = vm.Rating,
                Comment = vm.Comment,
                ReviewDate = System.DateTime.Now,
                UserId = userId
            };

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Books", new { id = vm.BookId });
        }
    }
}
