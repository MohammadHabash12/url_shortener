using Microsoft.EntityFrameworkCore;
using url_shortener.Data;
using url_shortener.Services;
using url_shortener.Endpoints;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Default")
    )
);

builder.Services.AddScoped<ShortLinkService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// var id = url_shortener.Services.ShortCodeGenerator.NewId();
// Console.WriteLine($"{id} -> {url_shortener.Services.ShortCodeGenerator.Encode(id)}");

app.MapShortLinkEndpoints();

app.Run();

