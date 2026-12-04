using Flashcards.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Flashcards.Infrastructure.Database;

/// <summary>
///     Represents the Entity Framework Core database context of the Flashcards application.
/// </summary>
/// <param name="options">The options used to configure the context.</param>
public class FlashcardsDbContext(DbContextOptions<FlashcardsDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Gets the set of boxes stored in the database.
    /// </summary>
    public DbSet<Box> Boxes => Set<Box>();

    /// <summary>
    /// Gets the set of cards stored in the database.
    /// </summary>
    public DbSet<Card> Cards => Set<Card>();

    /// <summary>
    /// Configures the database schema, including column lengths, indexes and the relationship between boxes and cards.
    /// </summary>
    /// <param name="modelBuilder">The builder used to construct the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Box>(b =>
        {
            b.Property(x => x.Name).HasMaxLength(Box.MaxNameLength).IsRequired();
            b.HasIndex(x => x.UserId);
        });
        modelBuilder.Entity<Card>(f =>
        {
            f.Property(x => x.Question).HasMaxLength(Card.MaxTextLength).IsRequired();
            f.Property(x => x.Answer).HasMaxLength(Card.MaxTextLength).IsRequired();
            f.HasIndex(x => new { x.BoxId, x.DueDate });
            f.HasOne<Box>().WithMany().HasForeignKey(x => x.BoxId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
