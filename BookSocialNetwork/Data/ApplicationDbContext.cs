using BookSocialNetwork.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Book> Books { get; set; }
    public DbSet<BookCatalog> BookCatalogs { get; set; } // Добавлено
    public DbSet<Comment> Comments { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BookCatalog>().HasData(
            new BookCatalog { Id = 1, Title = "1984", Author = "Джордж Оруэлл", Description = "Антиутопия" },
            new BookCatalog { Id = 2, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Description = "Классика" }
        );

        builder.Entity<Comment>()
            .Property(e => e.VotedUserIds)
            .HasConversion(v => string.Join(',', v), v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
    }
}
