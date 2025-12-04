using BookStoreSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class BookStoreDbContext : IdentityDbContext<ApplicationUser>
{
    public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options)
        : base(options) { }

    public DbSet<Book> Books { get; set; }
    public DbSet<Review> Reviews { get; set; }
}
