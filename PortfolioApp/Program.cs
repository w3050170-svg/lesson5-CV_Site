using PortfolioApp.Models;
using PortfolioApp.Services;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// הזרקת ההגדרות (User, Token) מקובץ הקונפיגורציה
builder.Services.Configure<GitHubSettings>(builder.Configuration.GetSection("GitHub"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache(); // נדרש עבור ה-Caching

// --- רישום השירותים וה-Decorator ---
// 1. רושמים את השירות הבסיסי (ה"פנימי") כ-Scoped
builder.Services.AddScoped<GitHubService>();

// 2. רושמים את הממשק IGitHubService כך שישתמש ב-CachedGitHubService (ה"עוטף")
// הקוד הזה מזריק ל-CachedGitHubService את ה-GitHubService ואת ה-IMemoryCache
builder.Services.AddScoped<IGitHubService>(provider =>
    new CachedGitHubService(
        provider.GetRequiredService<GitHubService>(),
        provider.GetRequiredService<IMemoryCache>()
    ));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();