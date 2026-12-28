namespace url_shortener.Models;

public class ShortLink
{
    public required long Id { get; set; }
    public required string LongUrl { get; set; }
    public required string ShortCode { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}