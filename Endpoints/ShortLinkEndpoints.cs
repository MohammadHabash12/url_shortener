using Microsoft.EntityFrameworkCore;
using url_shortener.Data;
using url_shortener.Services;

namespace url_shortener.Endpoints;

public record CreateLinkRequest(string Url);

public static class ShortLinkEndpoints
{
    public static void MapShortLinkEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/links", CreateAsync);
        app.MapGet("/{code:length(7)}", RedirectAsync);
    }

    private static async Task<IResult> CreateAsync(
        CreateLinkRequest request, ShortLinkService service)
    {
        var isValid =
            request.Url is { Length: <= 2048 } &&
            Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

        if (!isValid)
            return Results.BadRequest(new { error = "Provide a valid http or https URL." });

        var link = await service.CreateAsync(request.Url);

        return Results.Created($"/{link.ShortCode}", new { link.ShortCode });
    }

    private static async Task<IResult> RedirectAsync(string code, AppDbContext db)
    {
        var link = await db.ShortLinks
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.ShortCode == code);

        return link is null
            ? Results.NotFound()
            : Results.Redirect(link.LongUrl, permanent: true);
    }
}