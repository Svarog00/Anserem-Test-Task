using AnseremTest.Core;

// Entry point of the ASP.NET Core web service that exposes the Copy
// filling/filtering business rule over HTTP. It reuses the exact same
// AnseremTest.Core logic as the console application.

var builder = WebApplication.CreateBuilder(args);

// --- Configuration ------------------------------------------------------------
// The three rule lists are loaded once at startup through the shared
// ConfigLoader. The path can be overridden via the "CopyFilter:ConfigPath"
// setting (appsettings.json / environment variable / command line); otherwise
// config.json next to the application content root is used.
var configPath = builder.Configuration["CopyFilter:ConfigPath"];
if (string.IsNullOrWhiteSpace(configPath))
    configPath = Path.Combine(builder.Environment.ContentRootPath, "config.json");

var filterConfig = ConfigLoader.Load(configPath);

// --- Services -----------------------------------------------------------------
builder.Services.AddControllers();

// CopyFilterService only performs reads over immutable lookups, so a single
// instance is safe to share across concurrent requests.
builder.Services.AddSingleton(new CopyFilterService(filterConfig));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- HTTP pipeline ------------------------------------------------------------
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Exposes the entry point to the integration tests (WebApplicationFactory<Program>).
public partial class Program;
