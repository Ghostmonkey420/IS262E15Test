var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapRazorPages();

app.Run();

/// <summary>
/// This class is required for WebApplicationFactory integration tests.
/// </summary>
public partial class Program { }
