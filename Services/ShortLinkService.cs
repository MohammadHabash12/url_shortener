using Microsoft.EntityFrameworkCore;
using Npgsql;
using url_shortener.Data;
using url_shortener.Models;

namespace url_shortener.Services;

public class ShortLinkService(AppDbContext db)
{
    private const int MaxAttempts = 3;

    public async Task<ShortLink> CreateAsync(string longUrl)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var id = ShortCodeGenerator.NewId();
            var link = new ShortLink
            {
                Id = id,
                LongUrl = longUrl,
                ShortCode = ShortCodeGenerator.Encode(id)
            };

            db.ShortLinks.Add(link);

            try
            {
                await db.SaveChangesAsync();
                return link;
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // stop tracking the failed row, or the next save retries it too
                db.Entry(link).State = EntityState.Detached;
            }
        }

        throw new InvalidOperationException("Could not generate a unique short code.");
    }
}