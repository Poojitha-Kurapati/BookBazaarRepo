using BookBazaar.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BookBazaar.Data
{
    public class BookBazaarContext : DbContext
    {
        public BookBazaarContext(DbContextOptions<BookBazaarContext> options) :base(options) 
        {
        }
        public DbSet<Author> Author { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);  // ✅ Precision 18, Scale 2 for currency
        }
    }
}
