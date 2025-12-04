using Microsoft.AspNetCore.Mvc;
using BookStoreSystem.Services;
using BookStoreSystem.ViewModels;
using BookStoreSystem.Models;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace BookStoreSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IWebHostEnvironment _env;

        public BooksController(IBookService bookService, IWebHostEnvironment env)
        {
            _bookService = bookService;
            _env = env;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var books = await _bookService.GetAllWithReviewsAsync();

            var list = books.Select(b => new VM_BookListItem
            {
                BookId = b.BookId,
                BookName = b.BookName,
                Author = b.Author,
                Price = b.Price,
                CoverImagePath = b.CoverImagePath,
                AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 2) : 0
            });

            if (!string.IsNullOrWhiteSpace(search))
            {
                list = list.Where(x =>
                    (!string.IsNullOrWhiteSpace(x.BookName) && x.BookName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    || (!string.IsNullOrWhiteSpace(x.Author) && x.Author.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            return View(list);
        }

        public IActionResult Create() => View(new VM_BookCreateEdit());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VM_BookCreateEdit vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var book = new Book
            {
                BookName = vm.BookName,
                Author = vm.Author,
                Description = vm.Description,
                Genre = vm.Genre,
                Price = vm.Price,
                CreatedDate = DateTime.Now
            };

            if (vm.CoverImage != null && vm.CoverImage.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.CoverImage.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.CoverImage.CopyToAsync(stream);
                }
                book.CoverImagePath = "/images/" + fileName;
            }

            await _bookService.CreateAsync(book);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();

            var vm = new VM_BookCreateEdit
            {
                BookId = book.BookId,
                BookName = book.BookName,
                Author = book.Author,
                Description = book.Description,
                Genre = book.Genre,
                Price = book.Price,
                ExistingCoverPath = book.CoverImagePath
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VM_BookCreateEdit vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();

            book.BookName = vm.BookName;
            book.Author = vm.Author;
            book.Description = vm.Description;
            book.Genre = vm.Genre;
            book.Price = vm.Price;

            if (vm.CoverImage != null && vm.CoverImage.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.CoverImage.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.CoverImage.CopyToAsync(stream);
                }
                // optionally delete old file here
                book.CoverImagePath = "/images/" + fileName;
            }

            await _bookService.UpdateAsync(book);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetByIdWithReviewsAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
     
    }
}
