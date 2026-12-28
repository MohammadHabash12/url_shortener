using Microsoft.EntityFrameworkCore;
using url_shortener.Models;

namespace url_shortener.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ShortLink> ShortLinks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<ShortLink>(entity =>
    {
        entity.HasKey(u => u.Id);

        entity.Property(u => u.Id).ValueGeneratedNever();

        entity.Property(u => u.LongUrl)
            .IsRequired();

        entity.Property(u => u.ShortCode)
            .IsRequired()
            .HasMaxLength(7);

        entity.HasIndex(u => u.ShortCode)
            .IsUnique();
    });
}
}